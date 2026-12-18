#include "stdafx.h"
#include "McpServer.h"
#include "RDF.MCP.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// Application profile
static LPCTSTR szSection = _T("McpSettings");
static LPCTSTR szEnabled = _T("ServerEnabled");
static LPCTSTR szFixed = _T("ServerFixed");
static LPCTSTR szPort = _T("ServerPort");
static LPCTSTR szToken = _T("ServerToken");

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

bool CMcpServerSettings::Validate(CString& error) const
{
	if (!fixed) {
		return true;
	}

	if (port < 1 || port > 65535) {
		error = L"The port must be a number from 1 to 65535.";
		return false;
	}

	if (token.GetLength() < 16 || token.GetLength() > 256) {
		error = L"The token must be 16 to 256 characters long.";
		return false;
	}

	for (int i = 0; i < token.GetLength(); i++) {
		if (token[i] < L'!' || token[i] > L'~') {
			error = L"The token may contain only printable ASCII characters without spaces.";
			return false;
		}
	}

	return true;
}

bool CMcpServer::Start(const CMcpServerSettings& settings, CString& error)
{
	if (m_server) {
		return true;
	}

	if (!settings.Validate(error)) {
		return false;
	}

	// the token is validated to be ASCII
	CStringA token(settings.token);

	RDF_MCP_HttpOptions options = {};
	options.structSize = sizeof(options);
	if (settings.fixed) {
		options.port = settings.port;
		options.token = token;
	}

	RDF_MCP_EnableToolset("SDAI");
	auto res = RDF_MCP_HttpStart(RDF_MCP_API_VERSION, &options, NULL, &m_server);
	if (res != RDF_MCP_OK) {
		m_server = nullptr;
		error.Format(L"Failed to start MCP server: %s", (LPCWSTR)CString(RDF_MCP_ResultToString(res)));
		return false;
	}

	return true;
}

void CMcpServer::OnAppInit()
{
	if (AfxGetApp()->GetProfileInt(szSection, szEnabled, 0)) {
		CString error;
		if (!Enable(true, error)) {
			AfxMessageBox(error, MB_ICONWARNING);
		}
	}
}

void CMcpServer::OnAppExit()
{
	Stop();
}

bool CMcpServer::Enable(bool enable, CString& error)
{
	bool ok = true;

	Stop();

	if (enable) {
		ok = Start(LoadSettings(), error);
	}

	AfxGetApp()->WriteProfileInt(szSection, szEnabled, (enable && ok) ? 1 : 0);

	return ok;
}

CMcpServerSettings CMcpServer::LoadSettings() const
{
	auto app = AfxGetApp();

	CMcpServerSettings settings;
	settings.fixed = app->GetProfileInt(szSection, szFixed, 0) != 0;
	settings.port = app->GetProfileInt(szSection, szPort, 0);
	settings.token = app->GetProfileString(szSection, szToken, L"");
	return settings;
}

void CMcpServer::SaveSettings(const CMcpServerSettings& settings) const
{
	auto app = AfxGetApp();

	app->WriteProfileInt(szSection, szFixed, settings.fixed ? 1 : 0);
	app->WriteProfileInt(szSection, szPort, settings.port);
	app->WriteProfileString(szSection, szToken, settings.token);
}

bool CMcpServer::CreateMissingSettings(CString& error) const
{
	auto settings = LoadSettings();
	if (settings.port != 0 && !settings.token.IsEmpty()) {
		return true;
	}

	CMcpServer temporary;
	const CMcpServer* source = this;
	if (!IsRunning()) {
		if (!temporary.Start(CMcpServerSettings(), error)) {
			return false;
		}
		source = &temporary;
	}

	if (settings.port == 0) {
		settings.port = source->GetPort();
	}
	if (settings.token.IsEmpty()) {
		settings.token = source->GetToken();
	}

	SaveSettings(settings);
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
