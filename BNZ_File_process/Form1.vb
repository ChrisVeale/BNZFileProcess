Imports System.Math
Imports Microsoft.VisualBasic.VBMath
Imports System.Threading
Imports System.IO

'Main application page to carry out the replacement of the special characters from the bank statement file which Ozone cannot handle.
'   
'
'NOTE:- This application takes the original bank statement file *.TRN and replaces the content of columns 6, 7 and 8 with a stripped process string where "-", "/" and "." 
'       have been removed.  This is to allow Ozone to properly import that statement file
'
'Version 1.0 - Chris Veale - Initial release of the code that carries out the string replacement

Public Class Form1
    Inherits System.Windows.Forms.Form
    Dim fullarray() As String
    Dim comparitor As Integer = 1
    Dim contents As String
    Dim filetype As String = "*.TRN"
    Dim prffiletype As String = "*.PRF"
    Dim balfiletype As String = "*.BAL"
    Dim flufiletype As String = "*.FLU"
    Dim fileextn As String = ".TRN"

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents MainMenu1 As System.Windows.Forms.MainMenu
    Friend WithEvents MenuItem1 As System.Windows.Forms.MenuItem
    Friend WithEvents MenuItem4 As System.Windows.Forms.MenuItem
    Friend WithEvents ToolBar1 As System.Windows.Forms.ToolBar
    Friend WithEvents StatusBar1 As System.Windows.Forms.StatusBar
    Friend WithEvents ToolBarButton1 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton2 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton3 As System.Windows.Forms.ToolBarButton
    Friend WithEvents ToolBarButton4 As System.Windows.Forms.ToolBarButton
    Friend WithEvents StatusBarPanel1 As System.Windows.Forms.StatusBarPanel
    Friend WithEvents StatusBarPanel2 As System.Windows.Forms.StatusBarPanel
    Friend WithEvents Output05 As System.Windows.Forms.TextBox
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.MainMenu1 = New System.Windows.Forms.MainMenu(Me.components)
        Me.MenuItem1 = New System.Windows.Forms.MenuItem()
        Me.MenuItem4 = New System.Windows.Forms.MenuItem()
        Me.ToolBar1 = New System.Windows.Forms.ToolBar()
        Me.ToolBarButton1 = New System.Windows.Forms.ToolBarButton()
        Me.ToolBarButton2 = New System.Windows.Forms.ToolBarButton()
        Me.ToolBarButton4 = New System.Windows.Forms.ToolBarButton()
        Me.ToolBarButton3 = New System.Windows.Forms.ToolBarButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.StatusBar1 = New System.Windows.Forms.StatusBar()
        Me.StatusBarPanel1 = New System.Windows.Forms.StatusBarPanel()
        Me.StatusBarPanel2 = New System.Windows.Forms.StatusBarPanel()
        Me.Output05 = New System.Windows.Forms.TextBox()
        CType(Me.StatusBarPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StatusBarPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainMenu1
        '
        Me.MainMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem1})
        '
        'MenuItem1
        '
        Me.MenuItem1.Index = 0
        Me.MenuItem1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.MenuItem4})
        Me.MenuItem1.Text = "&File"
        '
        'MenuItem4
        '
        Me.MenuItem4.Index = 0
        Me.MenuItem4.Text = "E&xit"
        '
        'ToolBar1
        '
        Me.ToolBar1.Buttons.AddRange(New System.Windows.Forms.ToolBarButton() {Me.ToolBarButton1, Me.ToolBarButton2, Me.ToolBarButton4, Me.ToolBarButton3})
        Me.ToolBar1.DropDownArrows = True
        Me.ToolBar1.ImageList = Me.ImageList1
        Me.ToolBar1.Location = New System.Drawing.Point(0, 0)
        Me.ToolBar1.Name = "ToolBar1"
        Me.ToolBar1.ShowToolTips = True
        Me.ToolBar1.Size = New System.Drawing.Size(792, 42)
        Me.ToolBar1.TabIndex = 2
        '
        'ToolBarButton1
        '
        Me.ToolBarButton1.ImageIndex = 2
        Me.ToolBarButton1.Name = "ToolBarButton1"
        Me.ToolBarButton1.Text = "Open File"
        Me.ToolBarButton1.ToolTipText = "Open file to process"
        '
        'ToolBarButton2
        '
        Me.ToolBarButton2.Enabled = False
        Me.ToolBarButton2.ImageIndex = 4
        Me.ToolBarButton2.Name = "ToolBarButton2"
        Me.ToolBarButton2.Text = "Process File"
        Me.ToolBarButton2.ToolTipText = "Process the currently opened file"
        '
        'ToolBarButton4
        '
        Me.ToolBarButton4.Enabled = False
        Me.ToolBarButton4.ImageIndex = 3
        Me.ToolBarButton4.Name = "ToolBarButton4"
        Me.ToolBarButton4.Text = "Write File"
        Me.ToolBarButton4.ToolTipText = "Write new file format"
        Me.ToolBarButton4.Visible = False
        '
        'ToolBarButton3
        '
        Me.ToolBarButton3.ImageIndex = 5
        Me.ToolBarButton3.Name = "ToolBarButton3"
        Me.ToolBarButton3.Text = "Exit"
        Me.ToolBarButton3.ToolTipText = "Exit this application"
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "")
        Me.ImageList1.Images.SetKeyName(1, "")
        Me.ImageList1.Images.SetKeyName(2, "")
        Me.ImageList1.Images.SetKeyName(3, "")
        Me.ImageList1.Images.SetKeyName(4, "")
        Me.ImageList1.Images.SetKeyName(5, "")
        '
        'StatusBar1
        '
        Me.StatusBar1.Location = New System.Drawing.Point(0, 544)
        Me.StatusBar1.Name = "StatusBar1"
        Me.StatusBar1.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.StatusBarPanel1, Me.StatusBarPanel2})
        Me.StatusBar1.ShowPanels = True
        Me.StatusBar1.Size = New System.Drawing.Size(792, 22)
        Me.StatusBar1.TabIndex = 3
        '
        'StatusBarPanel1
        '
        Me.StatusBarPanel1.Name = "StatusBarPanel1"
        Me.StatusBarPanel1.Width = 600
        '
        'StatusBarPanel2
        '
        Me.StatusBarPanel2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.StatusBarPanel2.Name = "StatusBarPanel2"
        Me.StatusBarPanel2.Width = 200
        '
        'Output05
        '
        Me.Output05.Location = New System.Drawing.Point(390, 48)
        Me.Output05.Multiline = True
        Me.Output05.Name = "Output05"
        Me.Output05.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Output05.Size = New System.Drawing.Size(384, 242)
        Me.Output05.TabIndex = 7
        Me.Output05.WordWrap = False
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(792, 566)
        Me.Controls.Add(Me.Output05)
        Me.Controls.Add(Me.StatusBar1)
        Me.Controls.Add(Me.ToolBar1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Menu = Me.MainMenu1
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BNZ_File_process"
        CType(Me.StatusBarPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StatusBarPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    '************************************************************************
    '
    '   Function       - reformat
    '   Variable List  - origstring - String to replace  
    '   Process        - replace "-", "/" and "." from the origstring and return the result.
    '   Returns        - Reformatted string
    '
    '************************************************************************
    Public Function reformat(ByVal origstring As String) As String
        'replace the "-" "/" and "." in the string and return the result
        reformat = Replace(Replace(Replace(origstring, "-", ""), "/", ""), ".", "")
    End Function

    '************************************************************************
    '
    '   Function       - ProcessFiles
    '   Variable List  - None
    '   Process        - loop through the file line by line and element by 
    '                    element ereplacing the necessary text if required
    '   Returns        - Nothing
    '
    '************************************************************************
    Private Sub ProcessFiles()
        Dim outputstring05 As String = ""
        Dim linearray() As String
        Dim si As Integer
        Dim i As Integer

        Try
            'loop through the file lines one by one
            For si = 0 To fullarray.GetUpperBound(0)
                'split the lines into the individial elements
                linearray = fullarray(si).Split(",")
                'prep ready to receive the output format
                outputstring05 = ""

                'loop through the individual elements
                For i = 0 To linearray.GetUpperBound(0)
                    'if this is an item we need to change
                    If i = 6 Or i = 7 Or i = 8 Then
                        'replace the "-" "/" and "." in the element
                        outputstring05 = outputstring05 & reformat(linearray(i)) & ","
                    Else
                        'add the element without changing anything
                        outputstring05 = outputstring05 & linearray(i) & ","
                    End If
                Next
                'now remove the last comma to make the line identical in format to the original
                outputstring05 = outputstring05.Substring(0, Len(outputstring05) - 1)

                'add the line to the output textbox ready to be written to the file
                Output05.AppendText(outputstring05)
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
        End Try
    End Sub

    '************************************************************************
    '
    '   Function       - WriteTextFile
    '   Variable List  - path   - Path of the file to write data to
    '                  - value  - Content to write to the file
    '   Process        - Creates the file and writes the contents using a streamwriter
    '   Returns        - Nothing
    '
    '************************************************************************
    Sub WriteTextFile(ByVal path As String, ByVal value As String)
        'Prep ready to write the information
        Dim ssr As StreamWriter
        ssr = New StreamWriter(path)
        'write the information to the file
        ssr.Write(value)
        'close the stream
        ssr.Close()
    End Sub

    '************************************************************************
    '
    '   Function       - ReadTextFile
    '   Variable List  - path - Path of the file to read  
    '   Process        - Opens the file and reads the contents into a string value using a streamreader
    '   Returns        - Contents of the file
    '
    '************************************************************************
    Function ReadTextFile(ByVal path As String) As String
        'prep ready to receive the information
        Dim sr As System.IO.StreamReader
        Dim Contents As String
        sr = New StreamReader(path)
        Contents = ""
        'read the file into the contents string
        Contents = sr.ReadToEnd
        'close the stream
        sr.Close()
        'return the file contents
        Return Contents
    End Function

    '************************************************************************
    '
    '   Function       - MoveFile
    '   Variable List  - movefiletype   - extension of files to move 
    '                  - location       - location where the file is to be moved to
    '   Process        - create location if needed and then
    '                  - move the file to the location specified
    '   Returns        - success
    '
    '************************************************************************
    Public Function MoveFile(ByVal movefiletype As String, ByVal location As String) As Long
        ' Create a reference to the current directory.
        Dim di As New DirectoryInfo(My.Settings.InputLocation)
        ' Create an array representing the files in the current directory.
        Dim fi As FileInfo() = di.GetFiles(movefiletype)
        Dim fiTemp As FileInfo
        'set up the place to move the files to
        Dim filepath As String = location
        'loop through the csv files
        Try

            For Each fiTemp In fi
                'skip any processed files already
                If fiTemp.Name.IndexOf(My.Settings.processedstring) = -1 Then
                    'this is one of the orig files so move it
                    If File.Exists(filepath & fiTemp.Name) Then
                        File.Delete(filepath & fiTemp.Name)
                    Else
                        If Not My.Computer.FileSystem.DirectoryExists(filepath) Then
                            'create the directory first
                            My.Computer.FileSystem.CreateDirectory(filepath)
                            'move the file
                            fiTemp.MoveTo(filepath & fiTemp.Name)
                        Else
                            'just move the file to the directory that already exists
                            fiTemp.MoveTo(filepath & fiTemp.Name)
                        End If
                    End If
                Else
                    'this is a processed file and we want to retain it
                End If
            Next fiTemp
        Finally
            'tidy up
            di = Nothing
            fi = Nothing
            fiTemp = Nothing
        End Try
    End Function


    '************************************************************************
    '
    '   Function       - Form1_Load
    '   Variable List  - Sender -   Windows initiating object
    '                  - e      -   Windows system event arguements
    '   Process        - Loop through the source files, executing the process 
    '                    and writing the output
    '   Returns        - Nothing
    '
    '************************************************************************
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'here we want to automatically process the files

        ' Create a reference to the current directory.
        Dim di As New DirectoryInfo(My.Settings.InputLocation)
        ' Create an array representing the files in the current directory.
        Dim fi As FileInfo() = di.GetFiles(filetype)
        Dim fiTemp As FileInfo
        'loop through the csv files
        Try

            For Each fiTemp In fi
                'prep for this file
                Output05.Text = ""
                contents = ""
                'read this file
                contents = ReadTextFile(fiTemp.FullName)
                'split into individual Lines
                fullarray = contents.Split(vbLf)
                'process the file to remove the special characters from columns 6, 7 and 8
                ProcessFiles()

                'write the processed data to the new file
                If Output05.Text <> "" Then
                    WriteTextFile(My.Settings.OutputLocation & "\" & Replace(fiTemp.Name, fileextn, "") & My.Settings.processedstring & fileextn, Output05.Text)
                End If
                'get the next file
            Next fiTemp
            'now we want to move the original files to somewhere else
            'first move the *.trn files 
            MoveFile(filetype, My.Settings.InputLocation & "\" & CStr(Now.Year) & "\" & CStr(Now.Month) & "\")
            'then move the files we have not touched to keep all in sync
            MoveFile(prffiletype, My.Settings.OutputLocation & "\")
            MoveFile(balfiletype, My.Settings.OutputLocation & "\")
            MoveFile(flufiletype, My.Settings.OutputLocation & "\")
        Finally
            'tidy up
            di = Nothing
            fi = Nothing
            fiTemp = Nothing
            'close the application
            Application.Exit()
        End Try

    End Sub
End Class


