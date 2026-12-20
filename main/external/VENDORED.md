# Vendored dependencies

These directories are tracked as source in the MonoDevelop repository. The revisions below identify the upstream bases. Each import also includes the local changes present at the time of vendoring.

| Directory | Upstream repository | Base revision |
| --- | --- | --- |
| `xwt` | [dotdevelop/xwt](https://github.com/dotdevelop/xwt) | `b191f50b079c49df4426302fe84c53baeec6c721` |
| `vs-editor-api` | [dotdevelop/vs-editor-api](https://github.com/dotdevelop/vs-editor-api) | `71b2d6b03ccaf515f5ccfeea85999b65bd9b22b4` |
| `debugger-libs` | [dotdevelop/debugger-libs](https://github.com/dotdevelop/debugger-libs) | `aae0e23e345caa1f3652b0e6b7d9e5bf49037ef3` |
| `guiunit` | [dotdevelop/guiunit](https://github.com/dotdevelop/guiunit) | `9affe4813987b009022ab7b10e55f81f4a37344c` |
| `nrefactory` | [dotdevelop/NRefactory](https://github.com/dotdevelop/NRefactory) | `60ac8e99c51e43a58a4dc124b9680fb73c2f974b` |

Keep each dependency's license and notices with its source. When updating a dependency, compare the new upstream revision against the recorded base, carry forward the local changes that still apply, and update the base revision above.
