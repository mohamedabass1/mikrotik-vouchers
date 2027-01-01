# Local Testing Guide

> RouterOS commands below are **unverified**. If one fails, note the exact error; that is a useful result. Run them on the **test VM only**.

## 1. Application

Install the .NET 10 SDK, then in the repository root:

```
dotnet restore
dotnet build
dotnet test
```

For running and creating the admin account, follow the `README.md` produced by the build.

## 2. Test router

1. Create a CHR VM with RouterOS v6 and add the matching User Manager extra package (both from mikrotik.com downloads).
2. Connect Hotspot to User Manager through RADIUS, and add a client VM to log in:

```
/tool user-manager router add customer=admin ip-address=127.0.0.1 shared-secret=test123
/radius add service=hotspot address=127.0.0.1 secret=test123
/ip hotspot profile set [find] use-radius=yes
```

## 3. Experiments

```
/tool user-manager profile limitation add name=t-lim owner=admin transfer-limit=1048576 uptime-limit=2m rate-limit-rx=1M rate-limit-tx=2M
/tool user-manager profile add name=t-prof owner=admin validity=5m starts-at=logon override-shared-users=1
/tool user-manager profile profile-limitation add profile=t-prof limitation=t-lim
/tool user-manager user add customer=admin username=t1 password=t1
/tool user-manager user print detail
/tool user-manager user create-and-activate-profile t1 customer=admin profile=t-prof
/tool user-manager user print detail
/tool user-manager session print detail
```

Then run the two `print detail` commands again:

1. after the first login,
2. after each limit is reached (time, data, online time). Use a fresh user for each,
3. after a second `create-and-activate-profile` on the same user.

Experiments E5 to E9 are listed in `routeros.md` section 7.

## 4. Send back to Claude

- The output of every `print detail`, labelled with the step.
- Any command errors, build errors and failing test output.
- Your exact RouterOS version.

Ask: "Update `routeros.md` and the v6 adapter from these results."

## 5. Before the live router

Complete E1 to E8, back up the router, add its address to `RouterOs:AllowedWriteHosts` only then, and start with an import preview followed by a 5-voucher batch.
