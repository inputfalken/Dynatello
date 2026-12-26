window.BENCHMARK_DATA = {
  "lastUpdate": 1798289184157,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Sending a Request Memory": [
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
        "date": 1798289183615,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 1104,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 1280,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 1280,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 39168,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 36792,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 9296,
            "unit": "B"
          }
        ]
      }
    ]
  }
}