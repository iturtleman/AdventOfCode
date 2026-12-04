@AGENTS.md

## Claude Code notes

- The user works in Visual Studio / VS Code on Windows alongside you. Assume `bin/` may be locked: build and test with `-o` into your scratchpad, and run tests in the foreground with a timeout rather than leaving background test hosts running.
- When reporting results, say which commands actually ran (e.g. "built, ran scratch console app; did not run `dotnet test`") and flag any expected values you computed but the user hasn't confirmed.
