#pragma once
#include "afxdialogex.h"


// CMcpServerDlg dialog: setting and connection details of the embedded MCP server

class CMcpServerDlg : public CDialogEx
{
	DECLARE_DYNAMIC(CMcpServerDlg)
public:
	CMcpServerDlg(CWnd* pParent = nullptr);   // standard constructor
	virtual ~CMcpServerDlg();

// Dialog Data
#ifdef AFX_DESIGN_TIME
	enum { IDD = IDD_MCPSERVER };
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	virtual BOOL OnInitDialog();

	DECLARE_MESSAGE_MAP()
	afx_msg void OnClickedEnable();
	afx_msg void OnClickedCopyUrl();
	afx_msg void OnClickedCopyToken();

private:
	void UpdateControls();
	void CopyToClipboard(const CString& text);

private:
	CButton m_enable;
	CString m_strPort;
	CString m_strUrl;
	CString m_strToken;
};
