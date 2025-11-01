Public Class frmSettings

    '位置からウィンドウ・ハンドルを取得するAPI
    Private Declare Function WindowFromPoint Lib "user32" Alias "WindowFromPoint" (ByVal x As Integer, ByVal y As Integer) As Integer

    '親ウィンドウのハンドルを取得するAPI
    Private Declare Function GetParent Lib "user32" Alias "GetParent" (ByVal hWnd As Integer) As Integer

    'デスクトップ・ウィンドウのハンドルを取得するAPI
    Private Declare Function GetDesktopWindow Lib "user32" Alias "GetDesktopWindow" () As Integer

    'ウィンドウの位置やサイズを変えるAPI
    Private Declare Function SetWindowPos Lib "user32" Alias "SetWindowPos" (ByVal hWnd As Integer, ByVal hWndInsertAfter As Integer, ByVal X As Integer, ByVal Y As Integer, ByVal cx As Integer, ByVal cy As Integer, ByVal wFlags As Integer) As Integer

    ' SetWindowPos APIで使う定数
    Private Const SWP_NOMOVE = &H2
    Private iHeight, iWidth As Integer  'ウィンドウの幅と高さ

    Private Sub StartResize(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnResize.Click
        Dim iLeft, iTop, iMaxWidth, iMaxHeight As Integer

        iLeft = SystemInformation.VirtualScreen.Left
        iTop = SystemInformation.VirtualScreen.Top
        iMaxWidth = SystemInformation.VirtualScreen.Width
        iMaxHeight = SystemInformation.VirtualScreen.Height

        If Not Integer.TryParse(txtWidth.Text, iWidth) OrElse _
                (iWidth < iLeft Or iWidth > iMaxWidth) Then
            MessageBox.Show("正しい幅を入力してください")
            txtWidth.Focus()
            Exit Sub
        End If
        If Not Integer.TryParse(txtHeight.Text, iHeight) OrElse _
                (iHeight < iTop Or iHeight > iMaxHeight) Then
            MessageBox.Show("正しい高さを入力してください")
            txtHeight.Focus()
            Exit Sub
        End If
        ' マウスをキャプチャする
        Me.Capture = True
    End Sub

    Private Sub ResizeWindow(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseDown
        Dim hWndTarget As Integer

        ' マウスの位置からウィンドウ・ハンドルを取得する
        hWndTarget = WindowFromPoint(Cursor.Position.X, Cursor.Position.Y)

        ' フレーム・ウィンドウのハンドルを取得する
        hWndTarget = getframewindow(hWndTarget)

        ' フレーム・ウィンドウのサイズを変える
        SetWindowPos(hWndTarget, 0, 0, 0, iWidth, iHeight, SWP_NOMOVE)

        ' マウスのキャプチャを解放する
        Me.Capture = False
    End Sub

    Private Function GetFrameWindow(ByVal hTarget As Integer) As Integer
        Dim hDesktop, hParent As Integer

        ' デスクトップの(ンドルを取得する
        hDesktop = GetDesktopWindow()

        ' ターゲットとなるウィンドウの親ウィンドウのハンドルを取得する
        hParent = GetParent(hTarget)

        ' 親がデスクトップかNothingになるまでさかのぼる
        Do While (Not (hParent = hDesktop Or hParent = Nothing))
            hTarget = hParent ' 親をターゲットにする
            hParent = GetParent(hTarget)
        Loop
        Return hTarget
    End Function

    Private Sub SelectSize(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbSize4.Click, rbSize3.Click, rbSize2.Click, rbSize1.Click
        If rbSize1.Checked Then
            setsize(640, 480)
        ElseIf rbSize2.Checked Then
            setsize(800, 600)
        ElseIf rbSize3.Checked Then
            setsize(1024, 768)
        Else
            setsize(1280, 1024)
        End If
    End Sub

    Private Sub SetSize(ByVal X, ByVal Y)
        txtWidth.Text = X
        txtHeight.Text = Y
    End Sub

    Private Sub ExitProc(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Application.Exit()
    End Sub
End Class
