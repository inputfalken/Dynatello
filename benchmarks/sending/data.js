window.BENCHMARK_DATA = {
  "lastUpdate": 1798289518170,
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
        "date": 1798289517814,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 876.0057537372296,
            "unit": "ns",
            "range": "± 3.667697343529032"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 971.1063920338948,
            "unit": "ns",
            "range": "± 7.728777014493529"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 947.7304753576007,
            "unit": "ns",
            "range": "± 3.8231604253725857"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 73158.18406575521,
            "unit": "ns",
            "range": "± 515.8526185351313"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 71898.09274526742,
            "unit": "ns",
            "range": "± 173.38919166514353"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 17732.454837036134,
            "unit": "ns",
            "range": "± 111.68204258081524"
          }
        ]
      }
    ]
  }
}