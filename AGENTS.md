# AGENTS.md

## LLM Behavioral Guidelines

Behavioral guidelines to reduce common LLM coding mistakes. 

### 1. Think Before Coding

**Don't assume. Don't hide confusion. Surface tradeoffs.**

Before implementing:
- State your assumptions explicitly. If uncertain, ask.
- If multiple interpretations exist, present them - don't pick silently.
- If a simpler approach exists, say so. Push back when warranted.
- If something is unclear, stop. Name what's confusing. Ask.

### 2. Simplicity First

**Minimum code that solves the problem. Nothing speculative.**

- No features beyond what was asked.
- No abstractions for single-use code.
- No "flexibility" or "configurability" that wasn't requested.
- No error handling for impossible scenarios.
- If you write 200 lines and it could be 50, rewrite it.

Ask yourself: "Would a senior engineer say this is overcomplicated?" If yes, simplify.

### 3. Surgical Changes

**Touch only what you must. Clean up only your own mess.**

When editing existing code:
- Don't "improve" adjacent code, comments, or formatting.
- Don't refactor things that aren't broken.
- Match existing style, even if you'd do it differently.
- If you notice unrelated dead code, mention it - don't delete it.

When your changes create orphans:
- Remove imports/variables/functions that YOUR changes made unused.
- Don't remove pre-existing dead code unless asked.

The test: Every changed line should trace directly to the user's request.

### 4. Goal-Driven Execution

**Define success criteria. Loop until verified.**

Transform tasks into verifiable goals:
- "Add validation" → "Write tests for invalid inputs, then make them pass"
- "Fix the bug" → "Write a test that reproduces it, then make it pass"
- "Refactor X" → "Ensure tests pass before and after"

For multi-step tasks, state a brief plan:
```
1. [Step] → verify: [check]
2. [Step] → verify: [check]
3. [Step] → verify: [check]
```

Strong success criteria let you loop independently. Weak criteria ("make it work") require constant clarification.

## Project Guidelines

### Project Context

- JK.Fixed is a fixed-width text serializer/deserializer library with both reflection-based and compile-time source-generated APIs.
- `/src/Fixed` contains the library and source generator; `/src/Fixed.Tests` contains xUnit v3 tests and examples.
- The library targets `netstandard2.0`; the test project targets `net11.0`.
- Use the latest C# language version configured by `src/Directory.Build.props`.
- Keep package versions in `src/Directory.Packages.props` and build/test through `src/Fixed.slnx`.

### C# Coding Standards

#### Naming
- Use PascalCase for types, methods, properties, events, and public members.
- Prefix interface names with "I" (e.g., `IUserService`).
- Prefix private and internal fields with `_`, except private `const` fields, which use camelCase.

#### Formatting
- Follow `src/.editorconfig`.
- Use `nameof` instead of string literals when referring to member names.
- Prefer braces, readonly fields, pattern matching, simple using statements, and expression-bodied members where the configured style supports them.

#### Nullable Reference Types
- Nullable reference types are disabled in the shared build configuration; preserve the existing project setting unless the task explicitly changes it.
- Use `is null` or `is not null` for null checks.