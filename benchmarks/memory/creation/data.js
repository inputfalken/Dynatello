window.BENCHMARK_DATA = {
  "lastUpdate": 1798289224291,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Creating a Handler Memory": [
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
        "date": 1798289223881,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 360,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 1168,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 2224,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 328,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 2184,
            "unit": "B"
          }
        ]
      }
    ]
  }
}