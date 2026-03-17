
With SDK 10.0.103 the unit test passes:

```sh
docker compose run --build --rm test-103
```

Output:

```sh
Restore complete (0.6s)
  LinqToDbQueryTests net10.0 succeeded (3.3s) → bin/Debug/net10.0/LinqToDbQueryTests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /src/bin/Debug/net10.0/LinqToDbQueryTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  LinqToDbQueryTests test net10.0 succeeded (1.8s)

Test summary: total: 2, failed: 0, succeeded: 2, skipped: 0, duration: 1.8s
Build succeeded in 6.1s
```

With SDK 10.0.201 the unit test passes as well:

```sh
docker compose run --build --rm test-201
```

Output:

```sh
Restore complete (0.6s)
  LinqToDbQueryTests net10.0 succeeded (3.2s) → bin/Debug/net10.0/LinqToDbQueryTests.dll
NUnit Adapter 5.0.0.0: Test execution started
Running all tests in /src/bin/Debug/net10.0/LinqToDbQueryTests.dll
   NUnit3TestExecutor discovered 2 of 2 NUnit test cases using Current Discovery mode, Non-Explicit run
NUnit Adapter 5.0.0.0: Test execution complete
  LinqToDbQueryTests test net10.0 succeeded (1.8s)

Test summary: total: 2, failed: 0, succeeded: 2, skipped: 0, duration: 1.8s
Build succeeded in 6.0s
```