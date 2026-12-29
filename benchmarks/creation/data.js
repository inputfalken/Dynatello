window.BENCHMARK_DATA = {
  "lastUpdate": 1798579482639,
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
        "date": 1798290086761,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 40.475655832886694,
            "unit": "ns",
            "range": "± 0.9560124847318936"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 149.28451811566072,
            "unit": "ns",
            "range": "± 2.963484633744064"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 339.9611638566138,
            "unit": "ns",
            "range": "± 16.782036388314413"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 37.39434090256691,
            "unit": "ns",
            "range": "± 0.5780441820326518"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 354.0427822536892,
            "unit": "ns",
            "range": "± 7.621149508316757"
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
        "date": 1798291515313,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 53.823487616286556,
            "unit": "ns",
            "range": "± 3.0518852012244113"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 204.55309009044728,
            "unit": "ns",
            "range": "± 7.96803030801"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 401.9763417859231,
            "unit": "ns",
            "range": "± 12.278875120463503"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 46.8420275553413,
            "unit": "ns",
            "range": "± 1.873397282617203"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 447.47050791978836,
            "unit": "ns",
            "range": "± 11.717320981071289"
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
        "date": 1798412180587,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 79.31900507211685,
            "unit": "ns",
            "range": "± 1.1656075998118198"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 285.04405466715497,
            "unit": "ns",
            "range": "± 5.039592078033409"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 598.3560347557068,
            "unit": "ns",
            "range": "± 6.954544476822528"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 68.39506835142771,
            "unit": "ns",
            "range": "± 0.7284240713503777"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 624.5344825108846,
            "unit": "ns",
            "range": "± 5.6614135253792774"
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
        "date": 1798412672372,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 35.21129930936373,
            "unit": "ns",
            "range": "± 0.3934011838706396"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 129.6135430071089,
            "unit": "ns",
            "range": "± 2.8144471319029374"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 271.8464238802592,
            "unit": "ns",
            "range": "± 3.3926326659308894"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 31.47861293256283,
            "unit": "ns",
            "range": "± 0.7580730377529409"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 307.3954800981464,
            "unit": "ns",
            "range": "± 14.452302647553502"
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
        "date": 1798412975535,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 57.604564888910815,
            "unit": "ns",
            "range": "± 1.451668147934867"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 463.7918308178584,
            "unit": "ns",
            "range": "± 11.856644779480696"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 1452.4960549672444,
            "unit": "ns",
            "range": "± 21.566694265205047"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 47.0688836256663,
            "unit": "ns",
            "range": "± 0.5636883958106683"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 1451.0362048830305,
            "unit": "ns",
            "range": "± 41.250765285502276"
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
        "date": 1798413266004,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 67.66969823395765,
            "unit": "ns",
            "range": "± 1.9865800812807912"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 602.8104758580525,
            "unit": "ns",
            "range": "± 8.326508670560239"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 1888.83669424057,
            "unit": "ns",
            "range": "± 8.375066193425015"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 56.71974194943905,
            "unit": "ns",
            "range": "± 1.3396232198090965"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 1910.7774393717448,
            "unit": "ns",
            "range": "± 25.50248248036081"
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
        "date": 1798419648637,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 51.29314192334811,
            "unit": "ns",
            "range": "± 0.38936840306835213"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 413.364290104972,
            "unit": "ns",
            "range": "± 8.562557223015759"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 1276.504764344957,
            "unit": "ns",
            "range": "± 35.01884563261248"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 43.409029161930086,
            "unit": "ns",
            "range": "± 0.295670609158909"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 1364.0828455607095,
            "unit": "ns",
            "range": "± 17.3147082483107"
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
        "date": 1798465723030,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 35.707216056187946,
            "unit": "ns",
            "range": "± 0.4761443680969334"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 135.22342702320643,
            "unit": "ns",
            "range": "± 0.7421596033532679"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 396.33242188181197,
            "unit": "ns",
            "range": "± 2.9617693194541816"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 30.534997340043386,
            "unit": "ns",
            "range": "± 0.3562927135281266"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 389.06121233531405,
            "unit": "ns",
            "range": "± 1.1884364862053374"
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
        "date": 1798491628702,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 52.0854496032961,
            "unit": "ns",
            "range": "± 1.6610340887234676"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 218.46770666440327,
            "unit": "ns",
            "range": "± 4.049478104216147"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 609.7752252725454,
            "unit": "ns",
            "range": "± 8.349408779602843"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 44.153772606299476,
            "unit": "ns",
            "range": "± 0.3526890630925999"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 628.0342248916626,
            "unit": "ns",
            "range": "± 7.7229837367792085"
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
        "date": 1798493223113,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 41.79094591311046,
            "unit": "ns",
            "range": "± 0.6526247470070817"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 167.51402966854937,
            "unit": "ns",
            "range": "± 7.517208556053066"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 479.63869137234155,
            "unit": "ns",
            "range": "± 13.430870373171643"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 36.07975218347881,
            "unit": "ns",
            "range": "± 0.8905019355781801"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 463.804740746816,
            "unit": "ns",
            "range": "± 6.372133062811437"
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
        "date": 1798493522465,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 59.98937033812205,
            "unit": "ns",
            "range": "± 0.7456539477216596"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 286.5183169047038,
            "unit": "ns",
            "range": "± 3.0411450462343614"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 806.5477668444315,
            "unit": "ns",
            "range": "± 5.915564566747513"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 52.022647215769844,
            "unit": "ns",
            "range": "± 0.37318759002576785"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 804.06742922465,
            "unit": "ns",
            "range": "± 11.227978433314192"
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
        "date": 1798555520379,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 39.30520646572113,
            "unit": "ns",
            "range": "± 0.6778024910678538"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 152.08292660713195,
            "unit": "ns",
            "range": "± 1.3466380128870896"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 445.70503358840944,
            "unit": "ns",
            "range": "± 5.662270163034282"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 33.28435016473134,
            "unit": "ns",
            "range": "± 0.508721385532865"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 430.23153843198503,
            "unit": "ns",
            "range": "± 5.302170318724611"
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
        "date": 1798555820984,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 37.202725077930246,
            "unit": "ns",
            "range": "± 0.8464263708050465"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 145.14897184786588,
            "unit": "ns",
            "range": "± 3.4304927966719507"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 460.23283177263596,
            "unit": "ns",
            "range": "± 14.847192052367895"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 34.46017236458628,
            "unit": "ns",
            "range": "± 0.8160647368546843"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 417.93152956340623,
            "unit": "ns",
            "range": "± 10.23587359921466"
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
        "date": 1798568196541,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 51.41853019396464,
            "unit": "ns",
            "range": "± 0.8215431096099647"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 207.34813871383668,
            "unit": "ns",
            "range": "± 2.876671941944595"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 613.5964805603028,
            "unit": "ns",
            "range": "± 8.647170507926639"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 43.198827977975206,
            "unit": "ns",
            "range": "± 0.3315749318054536"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 586.6655466079712,
            "unit": "ns",
            "range": "± 5.639003734990455"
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
        "date": 1798569766156,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 51.93293283666883,
            "unit": "ns",
            "range": "± 0.6250047609742753"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 233.02644294102987,
            "unit": "ns",
            "range": "± 2.979700649221246"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 634.5751535551889,
            "unit": "ns",
            "range": "± 4.077613095228076"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 45.24799697995186,
            "unit": "ns",
            "range": "± 0.47800296226819466"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 660.8412069956462,
            "unit": "ns",
            "range": "± 4.227670664143661"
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
        "date": 1798579482146,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Get",
            "value": 60.402589831087326,
            "unit": "ns",
            "range": "± 1.301827531075576"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Put",
            "value": 282.8108151980809,
            "unit": "ns",
            "range": "± 2.613750276916264"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Update",
            "value": 812.3630739212036,
            "unit": "ns",
            "range": "± 7.9365189656859405"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Delete",
            "value": 50.719730283532826,
            "unit": "ns",
            "range": "± 0.8965159627484238"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.CreationBenchmarks.Create_Query",
            "value": 819.6385963303702,
            "unit": "ns",
            "range": "± 9.873700451749551"
          }
        ]
      }
    ]
  }
}