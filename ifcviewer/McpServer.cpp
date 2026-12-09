#include "stdafx.h"
#include "McpServer.h"
#include "RDF.MCP.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


typedef RDF_MCP_Result(RDF_MCP_CALL* GetStringFn)(RDF_MCP_HttpServerHandle, char*, size_t, size_t*);

static CString GetString(GetStringFn fn, RDF_MCP_HttpServerHandle server)
{
	size_t size = 0;
	fn(server, nullptr, 0, &size);
	if (size == 0) {
		return CString();
	}

	CStringA buffer;
	if (fn(server, buffer.GetBuffer((int)size), size, nullptr) != RDF_MCP_OK) {
		buffer.ReleaseBuffer(0);
		return CString();
	}
	buffer.ReleaseBuffer();

	return CString(CA2W(buffer, CP_UTF8));
}

CMcpServer::~CMcpServer()
{
	Stop();
}

bool CMcpServer::Start(CString& error)
{
	if (m_server) {
		return true;
	}

	RDF_MCP_HttpOptions options = {};
	options.structSize = sizeof(options);

	auto res = RDF_MCP_HttpStart(RDF_MCP_API_VERSION, &options, &m_server);
	if (res != RDF_MCP_OK) {
		m_server = nullptr;
		error.Format(L"Failed to start MCP server: %s", (LPCWSTR)CString(RDF_MCP_ResultToString(res)));
		return false;
	}

	return true;
}

void CMcpServer::Stop()
{
	if (m_server) {
		RDF_MCP_HttpStop(m_server);
		m_server = nullptr;
	}
}

UINT CMcpServer::GetPort() const
{
	RDF_MCP_HttpInfo info = {};
	info.structSize = sizeof(info);

	if (!m_server || RDF_MCP_HttpGetInfo(m_server, &info) != RDF_MCP_OK) {
		return 0;
	}

	return info.port;
}

CString CMcpServer::GetUrl() const
{
	return m_server ? GetString(RDF_MCP_HttpGetUrl, m_server) : CString();
}

CString CMcpServer::GetToken() const
{
	return m_server ? GetString(RDF_MCP_HttpGetToken, m_server) : CString();
}
