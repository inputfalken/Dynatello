window.BENCHMARK_DATA = {
  "lastUpdate": 1798579612280,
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
        "date": 1798289617485,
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
          "id": "099b0e9834188ac6c9b503024cdd53571a7b3296",
          "message": "Include the AWS client in the benchmark comparison (#66)\n\n* Run the real AWS client in the comparison\n\n* Show the other results when the comparison is missing\n\n* Show how requests compare with hand-written code\n\n* Keep every waiting benchmark run",
          "timestamp": "2026-12-26T13:58:31+01:00",
          "tree_id": "03d1936b9826064ec4f0230cee2dcd8684a42c56",
          "url": "https://github.com/inputfalken/Dynatello/commit/099b0e9834188ac6c9b503024cdd53571a7b3296"
        },
        "date": 1798290160063,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "93c4166c66ce21c4de9b525dfcc4d867bdfa48e8",
          "message": "Check the benchmarks on pull requests (#67)\n\n* Run every benchmark once on pull requests\n\n* Pin the benchmark action and rely on the exit code\n\n* Link to the benchmarks from the README",
          "timestamp": "2026-12-26T14:20:40+01:00",
          "tree_id": "a19c68b2b5db6cd09e6c97c02bb81370ec1cae95",
          "url": "https://github.com/inputfalken/Dynatello/commit/93c4166c66ce21c4de9b525dfcc4d867bdfa48e8"
        },
        "date": 1798291588217,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "9dddfadf2974f3c5c59118afac016b8cf0806b77",
          "message": "Settle the names and turn on all analysis rules (#69)\n\n* Turn on all .NET analysis rules for the library\n\n* Add the Async suffix to every asynchronous method\n\n* Rename IRequestHandler to IDynamoRequestHandler",
          "timestamp": "2026-12-27T23:54:08+01:00",
          "tree_id": "767b89bdde060ca4704265557121bcfc50211dab",
          "url": "https://github.com/inputfalken/Dynatello/commit/9dddfadf2974f3c5c59118afac016b8cf0806b77"
        },
        "date": 1798412510243,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "e6c46fd0488b9cb6650a9a3dc428409255364985",
          "message": "Require a client and refuse settings that give a wrong result (#70)\n\n* Require a client\n\n* Refuse settings that lose the result or that DynamoDB always refuses\n\n* Make a default query page an empty last page\n\n* Test that the client is required\n\n* Keep the primary constructor of DynamoTable\n\n* Say which value works in the exceptions of refused settings\n\nALL_NEW only works for updates, and a count is only complete when every page is added.\n\n* Refuse SPECIFIC_ATTRIBUTES, because a query cannot name the attributes",
          "timestamp": "2026-12-27T23:58:17+01:00",
          "tree_id": "25ed463b3d8c879a20e446f29586f08f073e60e6",
          "url": "https://github.com/inputfalken/Dynatello/commit/e6c46fd0488b9cb6650a9a3dc428409255364985"
        },
        "date": 1798412780790,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "fa7b7e5e8d266927e343bcffe486332f309a649e",
          "message": "Only allow names and values in expressions and add a Put with its own argument (#71)\n\n* Only allow names and values from the function in expressions\n\n* Add a Put that picks the item from the argument\n\n* Refuse a null argument in Put and document what the expression check misses\n\n* Correct the wording of the expression exceptions\n\n* Describe how to build a part of an expression\n\nThe exception and the documentation only mentioned names and values, although a part of type FormattableString works too.\n\n* Only accept letters and digits in the values of an expression\n\nDynamoDB documents no other characters, and DynamoDBGenerator never writes them.",
          "timestamp": "2026-12-28T00:01:09+01:00",
          "tree_id": "c419174d5d2147e3bc3072de42bddd35ee21e108",
          "url": "https://github.com/inputfalken/Dynatello/commit/fa7b7e5e8d266927e343bcffe486332f309a649e"
        },
        "date": 1798413083021,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "d22274f25295062d03fa3e2846ec89db9f334327",
          "message": "Describe what the package does on NuGet (#73)\n\n* Describe what the package does and stop asking for license acceptance\n\n* Mention DynamoDBGenerator 3 in the release notes\n\n* Link to the guide for moving from DynamoDBContext\n\n* Leave the install command of the package page to NuGet\n\nNuGet shows the command for the version of the page. Ours installs 0.15.3 until 1.0.0 is released, which cannot build the example.",
          "timestamp": "2026-12-28T00:03:28+01:00",
          "tree_id": "9540089cd7c06bfad5dd07e24e7c4785782f3aa1",
          "url": "https://github.com/inputfalken/Dynatello/commit/d22274f25295062d03fa3e2846ec89db9f334327"
        },
        "date": 1798413390335,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "470dbb581cf7a697219c11be2d87fd97d3af09e7",
          "message": "Let Configure use the argument (#74)\n\nA setting that changes for each call, such as the page size, no longer needs a new handler for each call.",
          "timestamp": "2026-12-28T01:58:07+01:00",
          "tree_id": "40442d7257cc8de01476126b0f0d33e8059307ec",
          "url": "https://github.com/inputfalken/Dynatello/commit/470dbb581cf7a697219c11be2d87fd97d3af09e7"
        },
        "date": 1798419714050,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 1152,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 1016,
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
          "id": "95497319759d922597b8837835b5dcbe579d6633",
          "message": "Choose expressions from the argument and create handlers with less memory (#75)\n\n* Choose expressions from the argument and create handlers with less memory\n\n* Keep own placeholders in functions that get the argument\n\n* Check the whole second request and name a test after what it checks\n\n* Explain functions that get the argument in fewer words\n\n* Shorten the title of a benchmark",
          "timestamp": "2026-12-28T14:46:38+01:00",
          "tree_id": "90fba1a83d747dc9b09d3300e6f51f79f5d25ecf",
          "url": "https://github.com/inputfalken/Dynatello/commit/95497319759d922597b8837835b5dcbe579d6633"
        },
        "date": 1798465874233,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "6534c1d8f6e5aa60d480788f1ec938191e5fb335",
          "message": "Add steps to count, get the first items and only update existing ones (#76)\n\n* Add steps to count and to get the first items of a query\n\nCounting needed the raw client, and stopping early still read a whole page unless the page size was set too.\n\n* Add steps to only update an existing item and to return it\n\nWithout a condition, an update can create an incomplete item. Asking for the updated item gave a result that could be null.\n\n* Read only the missing items after a pipeline added some\n\nNothing was left out of such a page, so the next request doesn't need to read more.\n\n* Test the new steps",
          "timestamp": "2026-12-28T21:57:43+01:00",
          "tree_id": "1bf2bef423b4acfd30952ae037b8633c8574d94d",
          "url": "https://github.com/inputfalken/Dynatello/commit/6534c1d8f6e5aa60d480788f1ec938191e5fb335"
        },
        "date": 1798491757621,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "11e02032c0caabb413706a1bb7b116ce6c1f9d13",
          "message": "Let callers choose the integer type of a count (#78)\n\nCount still returns an int. Count<TNumber> replaces LongCount and works with any integer type. A number that is too large for the type throws.",
          "timestamp": "2026-12-28T22:24:01+01:00",
          "tree_id": "51ab226766d934b3a9a91495d5459d80793fd6cb",
          "url": "https://github.com/inputfalken/Dynatello/commit/11e02032c0caabb413706a1bb7b116ce6c1f9d13"
        },
        "date": 1798493331579,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
            "email": "inputfalken@gmail.com",
            "name": "Robert Andersson",
            "username": "inputfalken"
          },
          "distinct": true,
          "id": "5951250b1e0b016be131564f687c1c19a8460ccc",
          "message": "Show what each handler returns in editors",
          "timestamp": "2026-12-28T22:29:29+01:00",
          "tree_id": "628568559aec9c1382369dc3c3bb774e6d22e478",
          "url": "https://github.com/inputfalken/Dynatello/commit/5951250b1e0b016be131564f687c1c19a8460ccc"
        },
        "date": 1798493801052,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "3a1d0e4ceab71a200dafe9f8581f76a8716d1315",
          "message": "Add a step to only save new items and find a forgotten range key early (#79)\n\n* Add a step to only save new items\n\nPut replaces an existing item without an error, so callers had to write the condition themselves. The generator now gives the partition key of every type, and MustExist uses it too.\n\n* Refuse a forgotten range key when the handler is created\n\nDynamoDB only refused it at the first request, with an unclear message.\n\n* Name both keys in the sample\n\nTwo keys in the wrong order give no error.\n\n* Test updates that DynamoDB accepts\n\nThe tests changed an attribute of the key, which DynamoDB always refuses.",
          "timestamp": "2026-12-29T15:42:58+01:00",
          "tree_id": "cbdd15c5f64b3c9df30312bdcf283876dc27a070",
          "url": "https://github.com/inputfalken/Dynatello/commit/3a1d0e4ceab71a200dafe9f8581f76a8716d1315"
        },
        "date": 1798555638044,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "b8920a88732e08e90bdd837ec3e1ea1285a8c4a8",
          "message": "Remove repeated code from Configure and the pipeline tests (#80)\n\n* Check the function of Configure in one place\n\n* Replace five pipeline classes in the tests with one\n\nEach was used by one test and repeated the same signature.",
          "timestamp": "2026-12-29T15:43:09+01:00",
          "tree_id": "45b6756313b92ab5f4fdb3039f73e0d28c4a2af7",
          "url": "https://github.com/inputfalken/Dynatello/commit/b8920a88732e08e90bdd837ec3e1ea1285a8c4a8"
        },
        "date": 1798555999343,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "53cbd3c436319ef9c26341a87cd03ee6e7163603",
          "message": "Make the release notes of the package true for every version (#82)\n\n* Make the release notes of the package true for every version\n\n* Match the release notes of the package with the upgrade guide",
          "timestamp": "2026-12-29T19:14:10+01:00",
          "tree_id": "a5f78cd900b439dd93eb3f7fbefc587d10d73abc",
          "url": "https://github.com/inputfalken/Dynatello/commit/53cbd3c436319ef9c26341a87cd03ee6e7163603"
        },
        "date": 1798568363808,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "a7d294f36662a0b5c76f463f796366e991389afb",
          "message": "Refuse empty expressions before a request is sent (#83)\n\nDynamoDB refused every such request, sometimes with an unclear message.",
          "timestamp": "2026-12-29T19:40:05+01:00",
          "tree_id": "bdf1b88c21ac88109314441d7e809aeab09a7e0b",
          "url": "https://github.com/inputfalken/Dynatello/commit/a7d294f36662a0b5c76f463f796366e991389afb"
        },
        "date": 1798570013941,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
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
          "id": "9c542b9c592236035485c9f23afa0673519da032",
          "message": "Fail the build when a change breaks the API of 1.0.0 (#84)",
          "timestamp": "2026-12-29T22:22:06+01:00",
          "tree_id": "3c82a7fe909f45d1787588aec75df717ddcbe35a",
          "url": "https://github.com/inputfalken/Dynatello/commit/9c542b9c592236035485c9f23afa0673519da032"
        },
        "date": 1798579611817,
        "tool": "customSmallerIsBetter",
        "benches": [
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
            "value": 3520,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 3416,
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
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 1400,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 2080,
            "unit": "B"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 1264,
            "unit": "B"
          }
        ]
      }
    ]
  }
}