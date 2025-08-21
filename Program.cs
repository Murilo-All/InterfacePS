Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

//Função para selecionar pastas
function Select-Folder {
    $dialog = New-Object System.Windows.Forms.FolderBrowserDialog
    if ($dialog.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
        return $dialog.SelectedPath
    }
    return $null
}

//Função para realizar o backup
function Start-Backup {
    param (
        [string]$Source,
        [string]$Destination
    )

    if (-not (Test-Path $Source)) {
        [System.Windows.Forms.MessageBox]::Show("Pasta de origem inválida!", "Erro")
        return
    }
    if (-not (Test-Path $Destination)) {
        [System.Windows.Forms.MessageBox]::Show("Pasta de destino inválida!", "Erro")
        return
    }

    try {
        $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
        $backupFolder = Join-Path $Destination "Backup_$timestamp"
        Copy-Item -Path $Source -Destination $backupFolder -Recurse -Force
        [System.Windows.Forms.MessageBox]::Show("Backup concluído com sucesso em:`n$backupFolder", "Sucesso")
    } catch {
        [System.Windows.Forms.MessageBox]::Show("Erro ao realizar backup: $($_.Exception.Message)", "Erro")
    }
}

//Criando a janela principal
$form = New-Object System.Windows.Forms.Form
$form.Text = "Sistema de Backup"
$form.Size = New-Object System.Drawing.Size(520,220)
$form.StartPosition = "CenterScreen"

//Label Origem
$lblSource = New-Object System.Windows.Forms.Label
$lblSource.Text = "Pasta de Origem:"
$lblSource.AutoSize = $true
$lblSource.Location = New-Object System.Drawing.Point(10,20)
$form.Controls.Add($lblSource)

//TextBox Origem
$txtSource = New-Object System.Windows.Forms.TextBox
$txtSource.Location = New-Object System.Drawing.Point(120,18)
$txtSource.Width = 250
$form.Controls.Add($txtSource)

//Botão Selecionar Origem
$btnSource = New-Object System.Windows.Forms.Button
$btnSource.Text = "Selecionar"
$btnSource.Location = New-Object System.Drawing.Point(380,16)
$btnSource.Add_Click({
    $folder = Select-Folder
    if ($folder) { $txtSource.Text = $folder }
})
$form.Controls.Add($btnSource)

//Label Destino
$lblDest = New-Object System.Windows.Forms.Label
$lblDest.Text = "Pasta de Destino:"
$lblDest.AutoSize = $true
$lblDest.Location = New-Object System.Drawing.Point(10,60)
$form.Controls.Add($lblDest)

//TextBox Destino
$txtDest = New-Object System.Windows.Forms.TextBox
$txtDest.Location = New-Object System.Drawing.Point(120,58)
$txtDest.Width = 250
$form.Controls.Add($txtDest)

//Botão Selecionar Destino
$btnDest = New-Object System.Windows.Forms.Button
$btnDest.Text = "Selecionar"
$btnDest.Location = New-Object System.Drawing.Point(380,56)
$btnDest.Add_Click({
    $folder = Select-Folder
    if ($folder) { $txtDest.Text = $folder }
})
$form.Controls.Add($btnDest)

//Botão Iniciar Backup
$btnBackup = New-Object System.Windows.Forms.Button
$btnBackup.Text = "Iniciar Backup"
$btnBackup.Location = New-Object System.Drawing.Point(190,110)
$btnBackup.Size = New-Object System.Drawing.Size(120,40)
$btnBackup.Add_Click({
    Start-Backup -Source $txtSource.Text -Destination $txtDest.Text
})
$form.Controls.Add($btnBackup)

//Executar a interface
$form.Add_Shown({$form.Activate()})
[void]$form.ShowDialog()
