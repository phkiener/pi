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

## Requirements

- `docker` and `git` in `$PATH`
- (for now) the image `phkiener/pi:latest`
    - run `docker -f build/Dockerfile . -t phkiener/pi:latest` from the repo root

## Next steps

- Support `XDG_WHATEVER_DIR` instead of hardcoding `~/.runpi` as directory
- Dump model setup into `~/.runpi/` somewhere and bind-mount it instead of baking it into the docker image
- Publish docker image to repository via workflow
- Some sort of cleanup I guess...?
- Pack as tool and AOT compile it via workflow
