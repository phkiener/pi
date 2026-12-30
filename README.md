# pi in a pod

It's very opinionated, tailored to my taste. I'll see if I keep using it.

```sh
run-pi new [--from base] [--repository repo] <branch>
```

Runs a preconfigured pi session in a new worktree for `branch`, based on master/main or `base` if given,
for the current repository or `repo` if given.

```sh
run-pi continue <session>
```

Continues a previously created session. `session` is the session identifier presented during a previous run.

### Notes

The worktree(s) are created in `/tmp/runpi/<session>`, which means they will *not* persist. You can run
`git worktree prune` to trim the deleted sessions from the original repo.
