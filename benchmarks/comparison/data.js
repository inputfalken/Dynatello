window.BENCHMARK_DATA = {
  "lastUpdate": 1798290019191,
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
          "id": "099b0e9834188ac6c9b503024cdd53571a7b3296",
          "message": "Include the AWS client in the benchmark comparison (#66)\n\n* Run the real AWS client in the comparison\n\n* Show the other results when the comparison is missing\n\n* Show how requests compare with hand-written code\n\n* Keep every waiting benchmark run",
          "timestamp": "2026-12-26T13:58:31+01:00",
          "tree_id": "03d1936b9826064ec4f0230cee2dcd8684a42c56",
          "url": "https://github.com/inputfalken/Dynatello/commit/099b0e9834188ac6c9b503024cdd53571a7b3296"
        },
        "date": 1798290018702,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 11516.841908772787,
            "unit": "ns",
            "range": "± 145.40628923582574"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 11169.980494907924,
            "unit": "ns",
            "range": "± 107.45404717092558"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 12384.23583984375,
            "unit": "ns",
            "range": "± 202.20479842218066"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16822.495407831102,
            "unit": "ns",
            "range": "± 359.72780023164194"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 17480.34589092548,
            "unit": "ns",
            "range": "± 253.89618969081073"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 28158.244175502234,
            "unit": "ns",
            "range": "± 451.23282377888125"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 138376.23893229166,
            "unit": "ns",
            "range": "± 1879.4776266140818"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 136734.42271205358,
            "unit": "ns",
            "range": "± 1243.601221004884"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 298770.8450520833,
            "unit": "ns",
            "range": "± 4025.2489071318273"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 14036.794512067523,
            "unit": "ns",
            "range": "± 91.59957858132368"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 13889.960530598959,
            "unit": "ns",
            "range": "± 178.32138497785695"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 26473.039655412947,
            "unit": "ns",
            "range": "± 335.3068727482823"
          }
        ]
      }
    ]
  }
}