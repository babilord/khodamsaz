# Deploy Khodamsaz from Ubuntu

Install Git, SSH, the SDK selected by `global.json`, Python with Playwright, and
Docker with Compose v2 or a local PostgreSQL 17 installation. Configure GitHub
access and the dedicated VPS key through private storage. Verify the VPS host
key against the expected fingerprint.

## Validate the release

Fetch main and confirm a clean checkout at the intended commit. Run every
command in [Build and test](README.md#build-and-test) and the fake-SMS browser
procedure in [Mobile OTP](README.md#mobile-otp-and-melipayamak). With the same
isolated fixture run:

```sh
python tests/verify_listing_validation.py http://localhost:5180
python tests/verify_price_input.py
```

Record test results and the exact commit. Review migration SQL against the
deployed migration history and exercise pending migrations on disposable data.

## Back up production

On the VPS inspect the active Compose project, service IDs, image ID, version,
mounts, migration history, health and available disk space. Keep the existing
image under a rollback tag. Set `umask 077` and create a private backup
directory with mode 0700. Save the original image, revision, effective
deployment inputs, environment files, and proxy and certificate configuration
in that directory. Keep all backup files on the VPS.

Run a custom-format `pg_dump` inside the database service using its configured
database credentials and redirect the binary output to a private file. Archive
uploads and Data Protection keys from their existing volumes using read-only
mounts. Check archive listings and checksums, and verify database restoration
into an isolated PostgreSQL 17 instance. Coordinate a brief write pause if a
consistent snapshot across uploads and database is required.

## Release and verify

Stage the exact tested source and build a revision-tagged image using the
repository Dockerfile. Use the existing Compose project, environment and
volume mappings with an image override. Render and compare configuration
privately, then apply the override with
`docker compose up -d --no-deps --no-build app` using the active project and
Compose file arguments. Verify the database container and volume mappings
match the pre-release inventory.

Inspect app startup and database connectivity. Verify HTTPS and redirects,
Persian RTL and mobile rendering, catalog, product images, candle category,
guest account entry, sitemap, robots and canonical URLs. Compare SMS
configuration privately and use the isolated fake fixture for tests that
send OTPs or write listings and declarations.

## Roll back

Point the same Compose override to the retained image and replace only the
app service. Check compatibility with any applied schema changes before
switching images. Recheck startup, HTTPS, listings and images. Restore the
backup to an isolated instance for diagnosis if necessary. Any production
data recovery must account for writes made since the backup.
