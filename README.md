# MyTarget SCIM Bridge

<!-- template -->
## Start here

This is a template. Click **Use this template** on GitHub to create your own repository, clone it, and name the connector after your target system. This needs the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```bash
dotnet run rename.cs Acme
```

That replaces `MyTarget` everywhere, in file names too. It also removes this section, the script and the template's license, so add a license of your own. Then commit the result.

[Writing a connector](https://github.com/iamrobbert/SCIM-Bridge/blob/main/docs/writing-a-connector.md) explains the rest.
<!-- /template -->

A SCIM Bridge connector that lets Entra ID provision users and groups into MyTarget.

| Project | |
|---|---|
| `src/MyTarget.Connector` | `MyTargetConnector`: implement the methods. `MyTargetClient` holds the target's API calls. |
| `src/MyTarget.Host` | The container: Program.cs wires SCIM Bridge to the connector. Dockerfile included. |
| `tests/MyTarget.Connector.Tests` | The SCIM Bridge conformance suite. |

## Packages

The SCIM Bridge packages come from nuget.org. Their version is `ScimBridgeVersion` in `Directory.Build.props`, and Dependabot opens a pull request when there is a new one.

## Develop

1. Implement `MyTargetConnector`. The comments in each method say what Entra expects.
2. Point the tests at a test instance and run them:
   ```bash
   export MyTarget__BaseUrl=https://test.mytarget.example
   export MyTarget__ApiKey=...
   dotnet test
   ```
   Without `MyTarget__BaseUrl` the conformance tests are skipped.

## Attribute mapping

The mapping is fixed in code. To change what lands in a MyTarget field, change what Entra sends in the SCIM attribute (Entra admin center → the app → Provisioning → Attribute mapping), for example `userPrincipalName` or `mail` into `userName`. Keep this table in step with `MyTargetConnector` and its `Schema`:

| SCIM attribute | MyTarget field | Notes |
|---|---|---|
| `id` | the user's id | MyTarget's own id, so the bridge needs no mapping table |
| `userName` | login | Entra's matching attribute; must be unique |
| `externalId` | | |
| `displayName` | | |
| `name.givenName` / `name.familyName` | | |
| `emails[type eq "work"].value` | | |
| `active` | | `false` disables the account |
| `urn:ietf:params:scim:schemas:extension:enterprise:2.0:User:department` | | |

Attributes not in the table are accepted and ignored, so Entra can send more than MyTarget stores.

`MyTargetConnector.Schema` lists the same attributes for `/Schemas` and `/ResourceTypes`. Delete it (and `IScimSchemaSource`) to advertise the full RFC 7643 schemas, enterprise extension included. It is discovery only: Entra doesn't read it.

## Run

```bash
docker build -f src/MyTarget.Host/Dockerfile -t mytarget-scim-bridge .
docker run -p 8080:8080 \
  -e Scim__Auth__BearerTokens__0=<secret for Entra> \
  -e MyTarget__BaseUrl=https://mytarget.example -e MyTarget__ApiKey=... \
  mytarget-scim-bridge
```

In Entra: Enterprise applications → New application → non-gallery app → Provisioning → Automatic, Tenant URL `https://<host>/scim/v2`, Secret Token as above.

## Commit messages

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/), such as `fix: handle an empty name`. CI checks the title of a pull request, which becomes the commit on `main`.

<!-- template -->
## License

[MIT](LICENSE)
<!-- /template -->
