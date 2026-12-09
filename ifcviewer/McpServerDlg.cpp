// McpServerDlg.cpp : implementation file
//

#include "stdafx.h"
#include "ifcviewer.h"
#include "afxdialogex.h"
#include "McpServerDlg.h"

// CMcpServerDlg dialog

IMPLEMENT_DYNAMIC(CMcpServerDlg, CDialogEx)

CMcpServerDlg::CMcpServerDlg(CWnd* pParent /*=nullptr*/)
	: CDialogEx(IDD_MCPSERVER, pParent)
{
}

CMcpServerDlg::~CMcpServerDlg()
{
}

void CMcpServerDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_MCP_ENABLE, m_enable);
	DDX_Control(pDX, IDC_MCP_FIXED, m_fixed);
	DDX_Control(pDX, IDC_MCP_PORT, m_editPort);
	DDX_Control(pDX, IDC_MCP_TOKEN, m_editToken);
	DDX_Text(pDX, IDC_MCP_PORT, m_strPort);
	DDX_Text(pDX, IDC_MCP_URL, m_strUrl);
	DDX_Text(pDX, IDC_MCP_TOKEN, m_strToken);
}


BEGIN_MESSAGE_MAP(CMcpServerDlg, CDialogEx)
	ON_BN_CLICKED(IDC_MCP_ENABLE, &CMcpServerDlg::OnClickedEnable)
	ON_BN_CLICKED(IDC_MCP_FIXED, &CMcpServerDlg::OnClickedFixed)
	ON_BN_CLICKED(IDC_MCP_APPLY, &CMcpServerDlg::OnClickedApply)
	ON_BN_CLICKED(IDC_MCP_COPY_URL, &CMcpServerDlg::OnClickedCopyUrl)
	ON_BN_CLICKED(IDC_MCP_COPY_TOKEN, &CMcpServerDlg::OnClickedCopyToken)
END_MESSAGE_MAP()


// CMcpServerDlg message handlers

BOOL CMcpServerDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	m_editToken.SetLimitText(256);

	UpdateControls();

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CMcpServerDlg::UpdateControls()
{
	auto& server = theApp.m_mcpServer;
	bool running = server.IsRunning();
	auto settings = theApp.GetMcpServerSettings();

	m_enable.SetCheck(running);
	m_fixed.SetCheck(settings.fixed);

	m_strPort.Empty();
	m_strToken.Empty();
	if (settings.fixed) {
		if (settings.port) {
			m_strPort.Format(L"%u", settings.port);
		}
		m_strToken = settings.token;
	}
	else if (running) {
		m_strPort.Format(L"%u", server.GetPort());
		m_strToken = server.GetToken();
	}
	m_strUrl = server.GetUrl();

	UpdateFixedControls();
	GetDlgItem(IDC_MCP_COPY_URL)->EnableWindow(running);
	GetDlgItem(IDC_MCP_COPY_TOKEN)->EnableWindow(running);

	UpdateData(FALSE);
}

void CMcpServerDlg::UpdateFixedControls()
{
	bool fixed = m_fixed.GetCheck() != 0;

	m_editPort.SetReadOnly(!fixed);
	m_editToken.SetReadOnly(!fixed);
	GetDlgItem(IDC_MCP_APPLY)->EnableWindow(fixed);
}

bool CMcpServerDlg::ReadFixedSettings(CMcpServerSettings& settings)
{
	UpdateData(TRUE);

	settings.fixed = true;
	settings.token = m_strToken;
	settings.port = 0;

	CString error;
	bool digits = !m_strPort.IsEmpty() && m_strPort.GetLength() <= 5;
	for (int i = 0; digits && i < m_strPort.GetLength(); i++) {
		digits = m_strPort[i] >= L'0' && m_strPort[i] <= L'9';
	}

	if (digits) {
		settings.port = (UINT)_wtoi(m_strPort);
	}

	if (!settings.Validate(error)) {
		AfxMessageBox(error, MB_ICONSTOP);
		return false;
	}

	return true;
}

void CMcpServerDlg::OnClickedEnable()
{
	bool enable = m_enable.GetCheck() != 0;

	if (enable && m_fixed.GetCheck()) {
		CMcpServerSettings settings;
		if (!ReadFixedSettings(settings)) {
			m_enable.SetCheck(FALSE);
			return;
		}
		theApp.SetMcpServerSettings(settings);
	}

	CString error;
	if (!theApp.EnableMcpServer(enable, error)) {
		AfxMessageBox(error, MB_ICONSTOP);
	}

	UpdateControls();
}

void CMcpServerDlg::OnClickedFixed()
{
	auto settings = theApp.GetMcpServerSettings();

	if (m_fixed.GetCheck()) {
		const wchar_t* warning =
			L"With a fixed port and token the server is reachable at the same address with the same token every time ifcViewer runs.\n\n"
			L"The token is stored unencrypted in the application profile (registry). Anyone who knows the token and the port, "
			L"or can read your profile, gets full access to the server. Use a long random token and do not share it.\n\n"
			L"Use a fixed port and token?";

		if (AfxMessageBox(warning, MB_YESNO | MB_ICONWARNING | MB_DEFBUTTON2) != IDYES) {
			m_fixed.SetCheck(FALSE);
			return;
		}

		// Values missing in the profile are taken from the running server or, if it is off, from a temporary one
		// that gets a free port and a generated token; values saved earlier are kept
		if (settings.port == 0 || settings.token.IsEmpty()) {
			CMcpServer temporary;
			CMcpServer* source = &theApp.m_mcpServer;
			CString error;
			if (!source->IsRunning()) {
				source = &temporary;
				if (!temporary.Start(CMcpServerSettings(), error)) {
					AfxMessageBox(error, MB_ICONSTOP);
					m_fixed.SetCheck(FALSE);
					return;
				}
			}

			if (settings.port == 0) {
				settings.port = source->GetPort();
			}
			if (settings.token.IsEmpty()) {
				settings.token = source->GetToken();
			}

			theApp.SetMcpServerSettings(settings);
		}

		m_strPort.Format(L"%u", settings.port);
		m_strToken = settings.token;
		UpdateData(FALSE);

		UpdateFixedControls();
	}
	else {
		settings.fixed = false;
		theApp.SetMcpServerSettings(settings);
		RestartServerIfRunning();
		UpdateControls();
	}
}

void CMcpServerDlg::OnClickedApply()
{
	CMcpServerSettings settings;
	if (!ReadFixedSettings(settings)) {
		return;
	}

	theApp.SetMcpServerSettings(settings);
	RestartServerIfRunning();
	UpdateControls();
}

void CMcpServerDlg::RestartServerIfRunning()
{
	if (theApp.m_mcpServer.IsRunning()) {
		CString error;
		if (!theApp.EnableMcpServer(true, error)) {
			AfxMessageBox(error, MB_ICONSTOP);
		}
	}
}

void CMcpServerDlg::OnClickedCopyUrl()
{
	CopyToClipboard(m_strUrl);
}

void CMcpServerDlg::OnClickedCopyToken()
{
	CopyToClipboard(m_strToken);
}

void CMcpServerDlg::CopyToClipboard(const CString& text)
{
	if (text.IsEmpty() || !OpenClipboard()) {
		return;
	}

	EmptyClipboard();

	size_t size = ((size_t)text.GetLength() + 1) * sizeof(wchar_t);
	HGLOBAL hMem = GlobalAlloc(GMEM_MOVEABLE, size);
	if (hMem) {
		memcpy(GlobalLock(hMem), text.GetString(), size);
		GlobalUnlock(hMem);
		if (!SetClipboardData(CF_UNICODETEXT, hMem)) {
			GlobalFree(hMem);
		}
	}

	CloseClipboard();
}
