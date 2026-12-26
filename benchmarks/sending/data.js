window.BENCHMARK_DATA = {
  "lastUpdate": 1798289182371,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Sending a Request": [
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
        "date": 1798289181867,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 413.09687121709186,
            "unit": "ns",
            "range": "± 1.620273856919566"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 410.4163632710775,
            "unit": "ns",
            "range": "± 1.9334809889846905"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 429.0507779121399,
            "unit": "ns",
            "range": "± 2.21951301299541"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 30793.129276820593,
            "unit": "ns",
            "range": "± 123.45177281740754"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 34766.62742732121,
            "unit": "ns",
            "range": "± 162.24187410943557"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 8034.509607950847,
            "unit": "ns",
            "range": "± 91.11196490194348"
          }
        ]
      }
    ]
  }
}