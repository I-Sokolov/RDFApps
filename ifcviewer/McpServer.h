#pragma once

struct RDF_MCP_HttpServer;

// Embedded RDF.MCP HTTP server, uses only the plain C API of RDF.MCP.h
class CMcpServer
{
public:
	CMcpServer() {}
	~CMcpServer();

	CMcpServer(const CMcpServer&) = delete;
	CMcpServer& operator=(const CMcpServer&) = delete;

	// Starts listening on 127.0.0.1 on a free port with a generated token; returns false and the reason in error on failure
	bool Start(CString& error);

	// Stops listening, waits for requests in progress; does nothing when not running
	void Stop();

	bool IsRunning() const { return m_server != nullptr; }

	UINT    GetPort() const;
	CString GetUrl() const;
	CString GetToken() const;

private:
	RDF_MCP_HttpServer* m_server = nullptr;
};
