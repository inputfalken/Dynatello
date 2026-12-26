window.BENCHMARK_DATA = {
  "lastUpdate": 1798289342671,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Comparison": [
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
        "date": 1798289341903,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 727.9168908437093,
            "unit": "ns",
            "range": "± 8.403801344376722"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 734.611368724278,
            "unit": "ns",
            "range": "± 2.210452400883603"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 7252.224578312465,
            "unit": "ns",
            "range": "± 25.071000110129916"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 984.6158487955729,
            "unit": "ns",
            "range": "± 5.215775781198586"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 918.3074276606242,
            "unit": "ns",
            "range": "± 5.586604911250325"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 11243.44619954427,
            "unit": "ns",
            "range": "± 49.033470183098814"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 172.97756627400716,
            "unit": "ns",
            "range": "± 1.783402039114895"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 156.25388617174966,
            "unit": "ns",
            "range": "± 0.8745563486906422"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 717.2208144848163,
            "unit": "ns",
            "range": "± 1.5208298229784207"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 13736.072846548897,
            "unit": "ns",
            "range": "± 41.27317057678308"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 14761.977019173759,
            "unit": "ns",
            "range": "± 54.27181725775642"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 145575.7147391183,
            "unit": "ns",
            "range": "± 636.9447047955072"
          }
        ]
      }
    ]
  }
}