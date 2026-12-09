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
	DDX_Text(pDX, IDC_MCP_PORT, m_strPort);
	DDX_Text(pDX, IDC_MCP_URL, m_strUrl);
	DDX_Text(pDX, IDC_MCP_TOKEN, m_strToken);
}


BEGIN_MESSAGE_MAP(CMcpServerDlg, CDialogEx)
	ON_BN_CLICKED(IDC_MCP_ENABLE, &CMcpServerDlg::OnClickedEnable)
	ON_BN_CLICKED(IDC_MCP_COPY_URL, &CMcpServerDlg::OnClickedCopyUrl)
	ON_BN_CLICKED(IDC_MCP_COPY_TOKEN, &CMcpServerDlg::OnClickedCopyToken)
END_MESSAGE_MAP()


// CMcpServerDlg message handlers

BOOL CMcpServerDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	UpdateControls();

	return TRUE;  // return TRUE unless you set the focus to a control
}

void CMcpServerDlg::UpdateControls()
{
	auto& server = theApp.m_mcpServer;
	bool running = server.IsRunning();

	m_enable.SetCheck(running);

	m_strPort.Empty();
	if (running) {
		m_strPort.Format(L"%u", server.GetPort());
	}
	m_strUrl = server.GetUrl();
	m_strToken = server.GetToken();

	GetDlgItem(IDC_MCP_COPY_URL)->EnableWindow(running);
	GetDlgItem(IDC_MCP_COPY_TOKEN)->EnableWindow(running);

	UpdateData(FALSE);
}

void CMcpServerDlg::OnClickedEnable()
{
	CString error;
	if (!theApp.EnableMcpServer(m_enable.GetCheck() != 0, error)) {
		AfxMessageBox(error, MB_ICONSTOP);
	}

	UpdateControls();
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
