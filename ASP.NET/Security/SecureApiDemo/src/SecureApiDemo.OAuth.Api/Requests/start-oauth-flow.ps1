
# Keycloak configuration
$keycloakUrl = "http://localhost:8080"
$realm = "SecureApiDemo"
$clientId = "secure-api-demo-client"
$redirectUri = "http://localhost:8765/callback"

# Generate PKCE code verifier
$randomBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($randomBytes)

$codeVerifier = [Convert]::ToBase64String($randomBytes)
$codeVerifier = $codeVerifier.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Generate S256 code challenge
$sha256 = [System.Security.Cryptography.SHA256]::Create()
$challengeBytes = $sha256.ComputeHash(
    [System.Text.Encoding]::ASCII.GetBytes($codeVerifier)
)

$codeChallenge = [Convert]::ToBase64String($challengeBytes)
$codeChallenge = $codeChallenge.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Generate state
$stateBytes = New-Object byte[] 32
$rng.GetBytes($stateBytes)

$state = [Convert]::ToBase64String($stateBytes)
$state = $state.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Build authorization URL
$authorizationUrl = "$keycloakUrl/realms/$realm/protocol/openid-connect/auth" +
    "?client_id=$clientId" +
    "&response_type=code" +
    "&redirect_uri=$([uri]::EscapeDataString($redirectUri))" +
    "&scope=openid%20profile%20email" +
    "&code_challenge=$codeChallenge" +
    "&code_challenge_method=S256" +
    "&state=$state"

# Display values needed for the token exchange
Write-Host "Code Verifier: $codeVerifier"
Write-Host "Code Challenge: $codeChallenge"
Write-Host "State:         $state"
Write-Host ""
Write-Host "Opening authorization page in Chrome..."

# Open Chrome
Start-Process "chrome.exe" -ArgumentList $authorizationUrl

$rng.Dispose()
$sha256.Dispose()
