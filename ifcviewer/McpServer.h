#pragma once

struct RDF_MCP_HttpServer;

// Settings stored in the application profile
struct CMcpServerSettings
{
	bool    fixed = false; // use the port and token below instead of a free port and a generated token
	UINT    port = 0;
	CString token;

	// Checks port and token when fixed is set; returns false and the reason in error if they are not acceptable
	bool Validate(CString& error) const;
};

// Embedded RDF.MCP HTTP server, uses only the plain C API of RDF.MCP.h
class CMcpServer
{
public:
	CMcpServer() {}
	~CMcpServer();

	CMcpServer(const CMcpServer&) = delete;
	CMcpServer& operator=(const CMcpServer&) = delete;

	// Call from the application InitInstance / ExitInstance; the server is off unless the user enabled it
	void OnAppInit();
	void OnAppExit();

	// Starts (restarts if running) or stops the server and saves the setting (off by default); on failure the setting is off.
	// Listens on 127.0.0.1 with the fixed port and token or, if not fixed, on a free port with a generated token;
	// returns false and the reason in error on failure
	bool Enable(bool enable, CString& error);

	bool IsRunning() const { return m_server != nullptr; }

	UINT    GetPort() const;
	CString GetUrl() const;
	CString GetToken() const;

	// Port and token settings in the application profile
	CMcpServerSettings LoadSettings() const;
	void SaveSettings(const CMcpServerSettings& settings) const;

	// Fills port and token that are not in the profile with the values of the running server or, if it is off,
	// with a free port and a generated token; the values saved earlier are kept
	bool CreateMissingSettings(CString& error) const;

private:
	bool Start(const CMcpServerSettings& settings, CString& error);
	void Stop();

private:
	RDF_MCP_HttpServer* m_server = nullptr;
};
