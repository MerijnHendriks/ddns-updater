# ddns-updater

Using hosting.nl to update dns entries.

## Build

```sh
dotnet build
```

## Run

### Bash

```sh
export HOSTINGNL_API_TOKEN="your_token_here"
export HOSTINGNL_DOMAIN="gateway.contoso.com"
dotnet run
```

### Command Prompt

```bat
set HOSTINGNL_API_TOKEN=your_token_here
set HOSTINGNL_DOMAIN=gateway.contoso.com
dotnet run
```

### Powershell

```ps1
$env:HOSTINGNL_API_TOKEN="your_token_here"
$env:HOSTINGNL_DOMAIN="gateway.contoso.com"
dotnet run
```