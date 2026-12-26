window.BENCHMARK_DATA = {
  "lastUpdate": 1798291351945,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Comparison Memory": [
      {
        "commit": {
          "author": {
            "email": "inputfalken@gmail.com",
            "name": "Robert Andersson",
            "username": "inputfalken"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "099b0e9834188ac6c9b503024cdd53571a7b3296",
          "message": "Include the AWS client in the benchmark comparison (#66)\n\n* Run the real AWS client in the comparison\n\n* Show the other results when the comparison is missing\n\n* Show how requests compare with hand-written code\n\n* Keep every waiting benchmark run",
          "timestamp": "2026-12-26T13:58:31+01:00",
          "tree_id": "03d1936b9826064ec4f0230cee2dcd8684a42c56",
          "url": "https://github.com/inputfalken/Dynatello/commit/099b0e9834188ac6c9b503024cdd53571a7b3296"
        },
        "date": 1798290020394,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 11913,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 11913,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 13585,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16753,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 16753,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 26413,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 126231,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 125903,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 315873,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 14505,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 14505,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 27399,
            "unit": "B"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "inputfalken@gmail.com",
            "name": "Robert Andersson",
            "username": "inputfalken"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "93c4166c66ce21c4de9b525dfcc4d867bdfa48e8",
          "message": "Check the benchmarks on pull requests (#67)\n\n* Run every benchmark once on pull requests\n\n* Pin the benchmark action and rely on the exit code\n\n* Link to the benchmarks from the README",
          "timestamp": "2026-12-26T14:20:40+01:00",
          "tree_id": "a19c68b2b5db6cd09e6c97c02bb81370ec1cae95",
          "url": "https://github.com/inputfalken/Dynatello/commit/93c4166c66ce21c4de9b525dfcc4d867bdfa48e8"
        },
        "date": 1798291351713,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 11913,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 11913,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 13585,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16753,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 16753,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 26413,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 126231,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 125903,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 315873,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 14505,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 14505,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 27399,
            "unit": "B"
          }
        ]
      }
    ]
  }
}