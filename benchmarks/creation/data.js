window.BENCHMARK_DATA = {
  "lastUpdate": 1798289511046,
  "repoUrl": "https://github.com/inputfalken/Dynatello",
  "entries": {
    "Creating a Handler": [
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
        "date": 1798289221934,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 56.23291642665863,
            "unit": "ns",
            "range": "± 0.6365324977565896"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 198.7873602045907,
            "unit": "ns",
            "range": "± 3.784911876855226"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 419.7462441126506,
            "unit": "ns",
            "range": "± 8.96567463625874"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 46.47200432221095,
            "unit": "ns",
            "range": "± 0.7426446143226686"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 441.0669825077057,
            "unit": "ns",
            "range": "± 8.659925754102645"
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
          "id": "6964e7ba8865dfd4eae6d006f3be394d08b2df3e",
          "message": "Improve the API documentation and check null arguments (#65)\n\n* Throw ArgumentNullException for every null argument\n\nExceptions name the argument of the called method. OnIndex no longer accepts null.\n\n* Improve the XML documentation of the public API",
          "timestamp": "2026-12-26T13:47:36+01:00",
          "tree_id": "845b13ac4cc87a289a85274e6285e68c0140030a",
          "url": "https://github.com/inputfalken/Dynatello/commit/6964e7ba8865dfd4eae6d006f3be394d08b2df3e"
        },
        "date": 1798289510749,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 50.68337553739548,
            "unit": "ns",
            "range": "± 0.3314348798513811"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 187.4211611014146,
            "unit": "ns",
            "range": "± 1.9098792502173136"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 398.59595578057423,
            "unit": "ns",
            "range": "± 2.760017179275399"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 47.97235336303711,
            "unit": "ns",
            "range": "± 0.6085662297948826"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 475.6731024424235,
            "unit": "ns",
            "range": "± 4.8055820633756925"
          }
        ]
      }
    ]
  }
}