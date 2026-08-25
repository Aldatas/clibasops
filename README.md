# c4c-njs-demo
C code to library usable by c# and js, demo

## Compile to .so

gcc -O2 -shared -fPIC src/demolib.c -o lib/library.so

## Make blazor work

Open up the port to accept in /etc/nftables.conf
Then sudo nft -f /etc/nftables.conf (or -c for checking)

## Release benchmark

Build and run the benchmark from `DemoWeb`:

```sh
dotnet build -c Release
dotnet run -c Release --no-build
```

Complete benchmark output:

```text
=== C vs C# Benchmark ===
Iterations: 10,000,000

--- Add ---
C# result: 50000015000000
C# time:   8.304 ms
C result:  50000015000000
C time:    16.862 ms
Ratio C/C#: 2.03x

--- Multiply ---
C# result: 50000055000007.61
C# time:   11.065 ms
C result:  50000055000007.61
C time:    30.459 ms
Ratio C/C#: 2.75x

=========================
```

The benchmark succeeded. The hosting process then failed to bind to `http://localhost:5190`; this does not affect the benchmark results.

Compared with the previous Debug timings:

| Operation | Language | Debug | Release | Absolute difference | Improvement |
| --- | --- | ---: | ---: | ---: | ---: |
| Add | C# | 48.496 ms | 8.304 ms | 40.192 ms faster | 82.877% |
| Add | C | 17.235 ms | 16.862 ms | 0.373 ms faster | 2.164% |
| Multiply | C# | 61.312 ms | 11.065 ms | 50.247 ms faster | 81.953% |
| Multiply | C | 30.845 ms | 30.459 ms | 0.386 ms faster | 1.251% |

The Release C/C# ratios are 2.03x for Add and 2.75x for Multiply.
