
// ifcviewer.h : main header file for the ifcviewer application
//
#pragma once

#ifndef __AFXWIN_H__
	#error "include 'stdafx.h' before including this file for PCH"
#endif

#include "resource.h"       // main symbols
#include "McpServer.h"


// CifcviewerApp:
// See ifcviewer.cpp for the implementation of this class
//

class CifcviewerApp : public CWinApp
{
public:
	CifcviewerApp();
	~CifcviewerApp();

	CMcpServer m_mcpServer;

	// Starts (restarts if running) or stops the embedded MCP server and saves the setting (off by default); on failure the setting is off
	bool EnableMcpServer(bool enable, CString& error);

	// Port and token settings of the embedded MCP server, a free port and a generated token by default
	CMcpServerSettings GetMcpServerSettings();
	void SetMcpServerSettings(const CMcpServerSettings& settings);


// Overrides
public:
	virtual BOOL InitApplication();
	virtual BOOL InitInstance();
	virtual int ExitInstance();

// Implementation
	afx_msg void OnAppAbout();
	DECLARE_MESSAGE_MAP()
	afx_msg void OnViewFaces();
	afx_msg void OnViewWireFrame();
};

extern CifcviewerApp theApp;
