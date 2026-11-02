$ErrorActionPreference = "Stop"

$Cli = Join-Path $env:LOCALAPPDATA "Programs\ai.opencode.desktop\resources\opencode-cli.exe"

# Existing persistent OpenCode sessions
$NemotronSession = "ses_e65595d83ffe2mFUVtL04ApY9M"
$DeepSeekSession = "ses_e65566aa4ffeGDWMqJVlUFTSxN"

$NemotronModel = "opencode/nemotron-3.5-super-vl-free#high"
$DeepSeekModel = "opencode/deepseek-v4.1-flash-free"

if (-not (Test-Path $Cli)) {
    throw "Could not find OpenCode CLI at: $Cli"
}

function Invoke-Model {
    param(
        [string]$Name,
        [string]$Model,
        [string]$Session,
        [string]$Prompt
    )

    Write-Host "`n===== $Name is thinking... =====" -ForegroundColor Cyan

    $events = @(& $Cli run --format json --session $Session --model $Model $Prompt 2>&1)
    $answerParts = @()

    foreach ($event in $events) {
        $line = [string]$event
        try {
            $obj = $line | ConvertFrom-Json -ErrorAction Stop
            if ($obj.type -eq "text" -and $obj.part.text) {
                $answerParts += [string]$obj.part.text
            }
            elseif ($obj.type -eq "error") {
                throw "OpenCode error: $($obj.error)"
            }
        }
        catch {
            if ($_.Exception.Message -like "OpenCode error:*") { throw }
            # Ignore non-JSON diagnostic lines; the CLI may emit them alongside JSONL.
        }
    }

    $answer = ($answerParts -join "").Trim()
    if ([string]::IsNullOrWhiteSpace($answer)) {
        throw "$Name returned no text. Check the OpenCode output above and try again."
    }

    Write-Host "`n--- $Name ---" -ForegroundColor Green
    Write-Host $answer
    return $answer
}

Write-Host "AI-to-AI Game Design Discussion" -ForegroundColor Magenta
Write-Host "Nemotron proposes; DeepSeek reviews. Three rounds, six responses."
Write-Host "Nothing is added to your GDD automatically."
$topic = Read-Host "`nWhat should they discuss?"

if ([string]::IsNullOrWhiteSpace($topic)) {
    Write-Host "No topic entered. Exiting."
    exit
}

$transcript = [System.Collections.Generic.List[string]]::new()
$transcript.Add("# AI Game Design Discussion")
$transcript.Add("")
$transcript.Add("**Topic:** $topic")
$transcript.Add("")
$transcript.Add("**Format:** 3 rounds; Nemotron and DeepSeek alternate; Joshua makes all final decisions.")
$transcript.Add("")

$previous = ""

for ($round = 1; $round -le 3; $round++) {
    Write-Host "`n========== ROUND $round OF 3 ==========" -ForegroundColor Yellow

    if ($round -eq 1) {
        $nPrompt = @"
You are the lead game designer for Robot Taste Game. Develop a clear, practical proposal for this topic:
$topic

State assumptions, explain the design, and identify unresolved decisions. Do not claim anything has been approved or added to the GDD. This is round 1 of 3. Be concise but useful.
"@
    }
    else {
        $nPrompt = @"
Continue the Robot Taste Game design discussion. This is round $round of 3.
Original topic: $topic

Here is the latest review and discussion context:
$previous

Respond to DeepSeek's points. Accept strong criticisms, explain disagreements, and revise your proposal where appropriate. Identify any decisions that still need Joshua's approval. Do not claim anything has been approved or added to the GDD.
"@
    }

    $nAnswer = Invoke-Model -Name "Nemotron" -Model $NemotronModel -Session $NemotronSession -Prompt $nPrompt
    $transcript.Add("## Round $round - Nemotron")
    $transcript.Add("")
    $transcript.Add($nAnswer)
    $transcript.Add("")

    $dPrompt = @"
You are the independent critical reviewer for Robot Taste Game. Review Nemotron's latest proposal for this topic:
$topic

Round $round of 3. Nemotron's response:
$nAnswer

Identify strengths, weaknesses, contradictions with the stated goals, implementation risks, and practical improvements. Be constructive and specific. Do not invent GDD facts. Do not claim anything has been approved or added to the GDD. End with the most important questions or decisions Joshua should consider.
"@

    $dAnswer = Invoke-Model -Name "DeepSeek" -Model $DeepSeekModel -Session $DeepSeekSession -Prompt $dPrompt
    $transcript.Add("## Round $round - DeepSeek Review")
    $transcript.Add("")
    $transcript.Add($dAnswer)
    $transcript.Add("")

    $previous = @"
Nemotron's latest proposal:
$nAnswer

DeepSeek's review:
$dAnswer
"@
}

$transcript.Add("---")
$transcript.Add("")
$transcript.Add("**Reminder:** This discussion is advisory only. Joshua decides what, if anything, enters the official GDD.")

$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$outFile = Join-Path (Get-Location) "AI-Discussion-$stamp.md"
$transcript | Set-Content -Path $outFile -Encoding UTF8

Write-Host "`nDiscussion complete!" -ForegroundColor Green
Write-Host "Saved transcript: $outFile" -ForegroundColor Cyan
Write-Host "Review it before deciding whether to update the GDD."
