# Local MailHog Setup for .NET Console App

This project uses `MailHog` as a local SMTP server for testing emails without sending real emails.

---

# Prerequisites

- Docker Desktop installed
- .NET Framework / .NET SDK

Docker Desktop:

https://www.docker.com/products/docker-desktop/

---

# Start MailHog

Run the following command:

```bash
docker run -d --name mailhog -p 1025:1025 -p 8025:8025 mailhog/mailhog
```

This exposes:

| Service | Port |
|---|---|
| SMTP | 1025 |
| Web UI | 8025 |

---

# Access MailHog UI

Open:

```text
http://localhost:8025
```

All sent emails will appear in the MailHog inbox.

---

# Important Notes

- MailHog does NOT send real emails.
- MailHog captures emails locally for testing purposes.
- Default SMTP port is `1025`.
- Default Web UI port is `8025`.

---

# Using MailHog from Another Machine

Replace `localhost` with IP address of the machine where Docker / MailHog is running.

```csharp
new SmtpClient("192.168.x.x", 1025);
```

Also ensure:

- Port `1025` is open in firewall
- Docker container is running
- The machine is reachable on the network

---

# Stop MailHog

```bash
docker stop mailhog
```

---

# Remove MailHog Container

```bash
docker rm -f mailhog
```

---

# References

MailHog GitHub:

https://github.com/mailhog/MailHog
