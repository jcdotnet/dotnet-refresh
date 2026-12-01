# Generate a cryptographically secure PKCE code verifier
$randomBytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($randomBytes)

$codeVerifier = [Convert]::ToBase64String($randomBytes)
$codeVerifier = $codeVerifier.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Generate the S256 code challenge
$sha256 = [System.Security.Cryptography.SHA256]::Create()
$challengeBytes = $sha256.ComputeHash(
    [System.Text.Encoding]::ASCII.GetBytes($codeVerifier)
)

$codeChallenge = [Convert]::ToBase64String($challengeBytes)
$codeChallenge = $codeChallenge.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Generate a random state value
$stateBytes = New-Object byte[] 32
$rng.GetBytes($stateBytes)

$state = [Convert]::ToBase64String($stateBytes)
$state = $state.TrimEnd('=').Replace('+', '-').Replace('/', '_')

# Display generated values
Write-Host "Code Verifier:  $codeVerifier"
Write-Host "Code Challenge: $codeChallenge"
Write-Host "State:          $state"

$rng.Dispose()
$sha256.Dispose()