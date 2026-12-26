window.BENCHMARK_DATA = {
  "lastUpdate": 1798289312051,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Creating a Request Memory": [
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
          "id": "f1622d6d72755a92d0ebbd3d0b6ab955d621549d",
          "message": "Add benchmarks with a public dashboard (#64)\n\n* Add benchmarks against hand-written code and the AWS SDK\n\n* Publish benchmark results on a dashboard",
          "timestamp": "2026-12-26T13:43:59+01:00",
          "tree_id": "30239b2ebe1f6ffaca9f8a1ed53face44abcf70c",
          "url": "https://github.com/inputfalken/Dynatello/commit/f1622d6d72755a92d0ebbd3d0b6ab955d621549d"
        },
        "date": 1798289311694,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 608,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 608,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 3600,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 640,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 640,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
            "unit": "B"
          }
        ]
      }
    ]
  }
}