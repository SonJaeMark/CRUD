<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        itemName = New TextBox()
        itemCode = New TextBox()
        itemId = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        addBtn = New Button()
        viewBtn = New Button()
        updateBtn = New Button()
        delBtn = New Button()
        DataGridView1 = New DataGridView()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(8, 424)
        Label1.Name = "Label1"
        Label1.Size = New Size(158, 20)
        Label1.TabIndex = 0
        Label1.Text = "Database Connetcion: "
        ' 
        ' itemName
        ' 
        itemName.Location = New Point(24, 104)
        itemName.Name = "itemName"
        itemName.Size = New Size(256, 27)
        itemName.TabIndex = 1
        ' 
        ' itemCode
        ' 
        itemCode.Location = New Point(24, 160)
        itemCode.Name = "itemCode"
        itemCode.Size = New Size(256, 27)
        itemCode.TabIndex = 2
        ' 
        ' itemId
        ' 
        itemId.Location = New Point(24, 48)
        itemId.Name = "itemId"
        itemId.ReadOnly = True
        itemId.Size = New Size(256, 27)
        itemId.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(24, 24)
        Label2.Name = "Label2"
        Label2.Size = New Size(61, 20)
        Label2.TabIndex = 4
        Label2.Text = "Item ID:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(24, 80)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 20)
        Label3.TabIndex = 5
        Label3.Text = "Item Name:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(24, 136)
        Label4.Name = "Label4"
        Label4.Size = New Size(78, 20)
        Label4.TabIndex = 6
        Label4.Text = "Item Code"
        ' 
        ' addBtn
        ' 
        addBtn.BackColor = Color.ForestGreen
        addBtn.ForeColor = SystemColors.ButtonHighlight
        addBtn.Location = New Point(24, 224)
        addBtn.Name = "addBtn"
        addBtn.Size = New Size(256, 29)
        addBtn.TabIndex = 7
        addBtn.Text = "ADD"
        addBtn.UseVisualStyleBackColor = False
        ' 
        ' viewBtn
        ' 
        viewBtn.BackColor = Color.LightSkyBlue
        viewBtn.Location = New Point(24, 264)
        viewBtn.Name = "viewBtn"
        viewBtn.Size = New Size(256, 29)
        viewBtn.TabIndex = 8
        viewBtn.Text = "VIEW"
        viewBtn.UseVisualStyleBackColor = False
        ' 
        ' updateBtn
        ' 
        updateBtn.BackColor = Color.Gold
        updateBtn.Location = New Point(24, 304)
        updateBtn.Name = "updateBtn"
        updateBtn.Size = New Size(256, 29)
        updateBtn.TabIndex = 9
        updateBtn.Text = "UPDATE"
        updateBtn.UseVisualStyleBackColor = False
        ' 
        ' delBtn
        ' 
        delBtn.BackColor = Color.Red
        delBtn.ForeColor = SystemColors.ButtonFace
        delBtn.Location = New Point(24, 344)
        delBtn.Name = "delBtn"
        delBtn.Size = New Size(256, 29)
        delBtn.TabIndex = 10
        delBtn.Text = "DELETE"
        delBtn.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(304, 40)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(472, 336)
        DataGridView1.TabIndex = 11
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(DataGridView1)
        Controls.Add(delBtn)
        Controls.Add(updateBtn)
        Controls.Add(viewBtn)
        Controls.Add(addBtn)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(itemId)
        Controls.Add(itemCode)
        Controls.Add(itemName)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents itemName As TextBox
    Friend WithEvents itemCode As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents addBtn As Button
    Friend WithEvents viewBtn As Button
    Friend WithEvents updateBtn As Button
    Friend WithEvents delBtn As Button
    Private WithEvents itemId As TextBox
    Friend WithEvents DataGridView1 As DataGridView

End Class
