window.BENCHMARK_DATA = {
  "lastUpdate": 1798289310310,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Creating a Request": [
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
        "date": 1798289309836,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 102.43156318022655,
            "unit": "ns",
            "range": "± 1.1056923827959357"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 98.61548912525177,
            "unit": "ns",
            "range": "± 0.3447397678864529"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1102.1579501812275,
            "unit": "ns",
            "range": "± 3.6202517812894284"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 928.0221058981759,
            "unit": "ns",
            "range": "± 4.739823394373433"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 328.05528548558556,
            "unit": "ns",
            "range": "± 4.208980643093895"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 231.91603045280164,
            "unit": "ns",
            "range": "± 1.4381017382741232"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 113.27175665753228,
            "unit": "ns",
            "range": "± 0.8208882109220068"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 103.6274551898241,
            "unit": "ns",
            "range": "± 2.059934802662367"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 295.223080268273,
            "unit": "ns",
            "range": "± 3.261264859611707"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 237.8005763053894,
            "unit": "ns",
            "range": "± 2.2107431677419753"
          }
        ]
      }
    ]
  }
}