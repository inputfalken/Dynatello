window.BENCHMARK_DATA = {
  "lastUpdate": 1798289616231,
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
        "date": 1798289615659,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 91.38557917277018,
            "unit": "ns",
            "range": "± 0.9351652204487595"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 88.13204940954844,
            "unit": "ns",
            "range": "± 0.9158732166612783"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 811.5644882642306,
            "unit": "ns",
            "range": "± 7.346269824791575"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 795.8745531354632,
            "unit": "ns",
            "range": "± 4.79534988711266"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 293.9512818018595,
            "unit": "ns",
            "range": "± 2.343288085282556"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 230.86200064818064,
            "unit": "ns",
            "range": "± 2.620066929697766"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 103.43062332073848,
            "unit": "ns",
            "range": "± 0.656563034058768"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 104.75251732667287,
            "unit": "ns",
            "range": "± 0.7629100051769501"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 254.141947778066,
            "unit": "ns",
            "range": "± 3.0238230675361772"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 201.23159322738647,
            "unit": "ns",
            "range": "± 2.1374414016586956"
          }
        ]
      }
    ]
  }
}