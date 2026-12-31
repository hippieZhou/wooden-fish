#Requires -Version 5.1
<#
.SYNOPSIS
    交互式生成用于 MSIX 打包签名的自签名代码签名证书 (.pfx / .cer)，
    并支持将 .pfx 的 Base64 内容直接复制到剪贴板以配置 GitHub Actions Secrets。

.DESCRIPTION
    所有敏感信息（如证书密码、发布者名称等）均通过运行时交互输入获取，
    脚本本身不包含任何硬编码敏感数据。对于带有默认值的选项，直接按回车即可使用默认值。

.EXAMPLE
    .\scripts\New-MsixSigningCert.ps1
#>

[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function ConvertFrom-SecureStringToPlainText {
    param([Parameter(Mandatory)][Security.SecureString]$SecureString)

    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($SecureString)
    try {
        return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
    }
}

function Read-TextWithDefault {
    param(
        [Parameter(Mandatory)][string]$Prompt,
        [Parameter(Mandatory)][string]$Default
    )

    $raw = Read-Host "$Prompt [默认: $Default]"
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return $Default
    }

    return $raw.Trim()
}

function Read-IntWithDefault {
    param(
        [Parameter(Mandatory)][string]$Prompt,
        [Parameter(Mandatory)][int]$Default,
        [int]$Min = [int]::MinValue,
        [int]$Max = [int]::MaxValue
    )

    while ($true) {
        $raw = Read-Host "$Prompt [默认: $Default]"
        if ([string]::IsNullOrWhiteSpace($raw)) {
            return $Default
        }

        $parsed = 0
        if ([int]::TryParse($raw.Trim(), [ref]$parsed) -and $parsed -ge $Min -and $parsed -le $Max) {
            return $parsed
        }

        Write-Warning "请输入 $Min 到 $Max 之间的整数，或直接按回车使用默认值 ($Default)。"
    }
}

function Read-YesNoWithDefault {
    param(
        [Parameter(Mandatory)][string]$Prompt,
        [Parameter(Mandatory)][bool]$Default
    )

    $hint = if ($Default) { 'Y/n' } else { 'y/N' }
    while ($true) {
        $raw = Read-Host "$Prompt [$hint]"
        if ([string]::IsNullOrWhiteSpace($raw)) {
            return $Default
        }

        switch -Regex ($raw.Trim()) {
            '^(?i)y(es)?$' { return $true }
            '^(?i)n(o)?$'  { return $false }
            default { Write-Warning "请输入 y 或 n，或直接按回车使用默认值。" }
        }
    }
}

function Read-ConfirmedPassword {
    while ($true) {
        $pwd1 = Read-Host '请输入证书私钥密码 (.pfx 密码，输入时不回显)' -AsSecureString
        if ($pwd1.Length -eq 0) {
            Write-Warning '密码不能为空，请重新输入。'
            continue
        }

        $pwd2 = Read-Host '请再次输入密码以确认' -AsSecureString

        $plain1 = ConvertFrom-SecureStringToPlainText -SecureString $pwd1
        $plain2 = ConvertFrom-SecureStringToPlainText -SecureString $pwd2
        $matched = [string]::Equals($plain1, $plain2, [StringComparison]::Ordinal)
        $plain1 = $null
        $plain2 = $null

        if ($matched) {
            return $pwd1
        }

        Write-Warning '两次输入的密码不一致，请重新输入。'
    }
}

Write-Host '=== MSIX 自签名代码签名证书生成向导 ===' -ForegroundColor Cyan
Write-Host '提示：带有 [默认: ...] 的选项可直接按回车使用默认值。' -ForegroundColor DarkGray
Write-Host ''

# 1. 读取发布者 Subject (需与 Package.appxmanifest 中的 Publisher 完全一致)
$publisherInput = Read-TextWithDefault -Prompt '请输入发布者名称 (例如 hippieZhou 或 CN=hippieZhou)' -Default 'hippieZhou'
$subject = if ($publisherInput -match '^(?i)CN=') { $publisherInput } else { "CN=$publisherInput" }

# 2. 证书显示名称（回车使用默认值）
$friendlyName = Read-TextWithDefault -Prompt '请输入证书友好名称' -Default 'WoodenFishApp Code Signing'

# 3. 有效期（年，回车使用默认值）
$validYears = Read-IntWithDefault -Prompt '请输入证书有效期（年，1-20）' -Default 3 -Min 1 -Max 20

# 4. 导出目录（默认使用当前执行路径，回车使用默认值）
$defaultOutputDir = (Get-Location).Path
$outputDir = Read-TextWithDefault -Prompt '请输入导出目录' -Default $defaultOutputDir

# 5. 安全读取并确认密码
$password = Read-ConfirmedPassword

# 6. 生成证书
Write-Host ''
Write-Host "正在生成代码签名证书 ($subject，有效期 $validYears 年)..." -ForegroundColor Yellow

$cert = New-SelfSignedCertificate `
    -Type Custom `
    -Subject $subject `
    -KeyUsage DigitalSignature `
    -FriendlyName $friendlyName `
    -CertStoreLocation 'Cert:\CurrentUser\My' `
    -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}') `
    -NotAfter (Get-Date).AddYears($validYears)

$certStorePath = "Cert:\CurrentUser\My\$($cert.Thumbprint)"

try {
    if (-not (Test-Path -LiteralPath $outputDir)) {
        New-Item -ItemType Directory -Path $outputDir -Force | Out-Null
    }

    $pfxPath = Join-Path $outputDir 'WoodenFishApp.pfx'
    $cerPath = Join-Path $outputDir 'WoodenFishApp.cer'

    Export-PfxCertificate -Cert $certStorePath -FilePath $pfxPath -Password $password | Out-Null
    Export-Certificate -Cert $certStorePath -FilePath $cerPath | Out-Null

    Write-Host ''
    Write-Host '证书导出成功！' -ForegroundColor Green
    Write-Host "  Subject    : $subject"
    Write-Host "  Thumbprint : $($cert.Thumbprint)"
    Write-Host "  NotAfter   : $($cert.NotAfter.ToString('yyyy-MM-dd'))"
    Write-Host "  PFX (私钥) : $pfxPath"
    Write-Host "  CER (公钥) : $cerPath"
    Write-Host ''

    # 7. 可选：将 PFX Base64 复制到剪贴板（默认 Y，不在终端打印明文）
    if (Read-YesNoWithDefault -Prompt '是否将 .pfx 的 Base64 内容复制到剪贴板，用于配置 GitHub Secret (MSIX_CERT_BASE64)？' -Default $true) {
        $pfxBytes = [IO.File]::ReadAllBytes($pfxPath)
        [Convert]::ToBase64String($pfxBytes) | Set-Clipboard
        [Array]::Clear($pfxBytes, 0, $pfxBytes.Length)
        Write-Host '已将 MSIX_CERT_BASE64 复制到剪贴板（未在终端输出）。' -ForegroundColor Green
    }

    # 8. 可选：是否从当前用户证书库移除刚创建的证书（默认 N）
    if (Read-YesNoWithDefault -Prompt '是否从当前用户证书库 (Cert:\CurrentUser\My) 中移除该证书？' -Default $false) {
        Remove-Item -LiteralPath $certStorePath -Force
        Write-Host '已从本地证书库移除临时证书。' -ForegroundColor DarkGray
    }

    Write-Host ''
    Write-Host '下一步配置提示：' -ForegroundColor Cyan
    Write-Host "  1. 确认 src/WoodenFishApp/Package.appxmanifest 中的 Publisher=\"$subject\""
    Write-Host '  2. 在 GitHub 仓库 Settings -> Secrets and variables -> Actions 中添加：'
    Write-Host '     - MSIX_CERT_BASE64   : 刚才复制到剪贴板的 Base64 内容'
    Write-Host '     - MSIX_CERT_PASSWORD : 你刚才输入的证书密码'
    Write-Host '  3. 请妥善保管或删除本地的 .pfx 文件，切勿提交到 Git 仓库。'
}
catch {
    if (Test-Path -LiteralPath $certStorePath) {
        Remove-Item -LiteralPath $certStorePath -Force -ErrorAction SilentlyContinue
    }
    throw
}
