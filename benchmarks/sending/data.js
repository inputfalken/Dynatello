window.BENCHMARK_DATA = {
  "lastUpdate": 1798579474846,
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
        "date": 1798290081999,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 428.00720943723405,
            "unit": "ns",
            "range": "± 7.624554253958476"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 455.1036767959595,
            "unit": "ns",
            "range": "± 7.459366337923582"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 453.70552077293394,
            "unit": "ns",
            "range": "± 13.161147636408465"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 35406.0028116862,
            "unit": "ns",
            "range": "± 550.4983639635915"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 34420.68061610631,
            "unit": "ns",
            "range": "± 330.6572454884067"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 7733.487511771066,
            "unit": "ns",
            "range": "± 117.81434156925738"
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
        "date": 1798291426274,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 686.4050870259603,
            "unit": "ns",
            "range": "± 4.277267540264211"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 785.1191899226262,
            "unit": "ns",
            "range": "± 2.6175614123452218"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 781.8232609203884,
            "unit": "ns",
            "range": "± 6.297445222248821"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 53830.469721867485,
            "unit": "ns",
            "range": "± 111.20568209756479"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 54170.5069492885,
            "unit": "ns",
            "range": "± 201.8244417093747"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 12608.007080078125,
            "unit": "ns",
            "range": "± 28.16949134346788"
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
        "date": 1798412207447,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 589.8179944356283,
            "unit": "ns",
            "range": "± 4.191345841551018"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 661.1801868166242,
            "unit": "ns",
            "range": "± 2.356317770287951"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 643.0869890213013,
            "unit": "ns",
            "range": "± 4.948459883993606"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 48788.63271484375,
            "unit": "ns",
            "range": "± 199.6215337806871"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 53411.184997558594,
            "unit": "ns",
            "range": "± 185.6298130122022"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 11804.30548400879,
            "unit": "ns",
            "range": "± 49.317051367296344"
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
        "date": 1798412687011,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 580.852094523112,
            "unit": "ns",
            "range": "± 3.3362400029765347"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 635.9890154520671,
            "unit": "ns",
            "range": "± 2.5487487640758326"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 651.7053044182913,
            "unit": "ns",
            "range": "± 4.695367137901976"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 49676.52427555965,
            "unit": "ns",
            "range": "± 148.9478321610404"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 48625.77296447754,
            "unit": "ns",
            "range": "± 99.86674923921494"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 11433.537329101562,
            "unit": "ns",
            "range": "± 58.057103657588385"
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
        "date": 1798412942400,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 446.312835420881,
            "unit": "ns",
            "range": "± 6.107721744579452"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 498.6982233683268,
            "unit": "ns",
            "range": "± 9.200951204283081"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 497.5530684334891,
            "unit": "ns",
            "range": "± 5.464918606912566"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 34589.35262189592,
            "unit": "ns",
            "range": "± 392.04427564427"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 33391.72741699219,
            "unit": "ns",
            "range": "± 477.9162311431661"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 7801.306643676758,
            "unit": "ns",
            "range": "± 78.52517793120235"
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
        "date": 1798413261652,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 550.3853290557861,
            "unit": "ns",
            "range": "± 3.9293770399378194"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 607.6567036946615,
            "unit": "ns",
            "range": "± 1.7436590933257619"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 604.5864456176757,
            "unit": "ns",
            "range": "± 8.486074923782642"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 41703.001302083336,
            "unit": "ns",
            "range": "± 264.67505576398156"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 42414.08387538365,
            "unit": "ns",
            "range": "± 81.62445695197415"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 10206.07078225272,
            "unit": "ns",
            "range": "± 26.132668527230884"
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
        "date": 1798419656703,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 625.5190205891927,
            "unit": "ns",
            "range": "± 7.038587083432123"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 677.1922543843588,
            "unit": "ns",
            "range": "± 2.9241756495526365"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 679.5880814393362,
            "unit": "ns",
            "range": "± 4.262203073073669"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 49770.9508972168,
            "unit": "ns",
            "range": "± 226.78963437431898"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 50704.439889090405,
            "unit": "ns",
            "range": "± 308.4168036326429"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 11862.219892229352,
            "unit": "ns",
            "range": "± 50.306272841565736"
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
        "date": 1798465766462,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 649.9287028993879,
            "unit": "ns",
            "range": "± 5.436945436545479"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 671.3575327736991,
            "unit": "ns",
            "range": "± 4.798522660023603"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 675.2452740987142,
            "unit": "ns",
            "range": "± 4.146367743774815"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 53739.500476074216,
            "unit": "ns",
            "range": "± 573.276807806629"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 50995.41802509014,
            "unit": "ns",
            "range": "± 144.1511373216682"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 11712.595646449498,
            "unit": "ns",
            "range": "± 40.165043208155375"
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
        "date": 1798491627312,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 821.0245616776602,
            "unit": "ns",
            "range": "± 3.843695701720307"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 927.3144957224528,
            "unit": "ns",
            "range": "± 8.91338110994147"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 909.6330404281616,
            "unit": "ns",
            "range": "± 5.941437986890216"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 73558.58849225726,
            "unit": "ns",
            "range": "± 353.3006665696716"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 71542.15841471354,
            "unit": "ns",
            "range": "± 285.6561386935284"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 17329.34697312575,
            "unit": "ns",
            "range": "± 38.280062162810275"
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
        "date": 1798493220827,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 732.7438087463379,
            "unit": "ns",
            "range": "± 5.443991285459663"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 771.8984921773275,
            "unit": "ns",
            "range": "± 2.1910946216567027"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 780.5201969827924,
            "unit": "ns",
            "range": "± 1.895278911390945"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 55372.55983189174,
            "unit": "ns",
            "range": "± 153.47919629290732"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 53497.2723811223,
            "unit": "ns",
            "range": "± 99.71745635602251"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 13217.385560099285,
            "unit": "ns",
            "range": "± 35.2760390719074"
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
        "date": 1798493545484,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 570.9859907150269,
            "unit": "ns",
            "range": "± 2.5577262798479703"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 620.0724773406982,
            "unit": "ns",
            "range": "± 2.2487120735313595"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 622.5740868886312,
            "unit": "ns",
            "range": "± 1.973041985144692"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 43150.101327078686,
            "unit": "ns",
            "range": "± 128.0394767771096"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 41175.9202718099,
            "unit": "ns",
            "range": "± 89.11127545464699"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 10260.620595296225,
            "unit": "ns",
            "range": "± 34.90353577377099"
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
        "date": 1798555538627,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 555.9288330759321,
            "unit": "ns",
            "range": "± 7.516069301942933"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 602.5227896826608,
            "unit": "ns",
            "range": "± 4.2195447269379605"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 617.3910743849618,
            "unit": "ns",
            "range": "± 4.927076579865863"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 42532.98881022135,
            "unit": "ns",
            "range": "± 222.23045285052106"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 41019.881038411455,
            "unit": "ns",
            "range": "± 128.92773599656533"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 10097.467612130302,
            "unit": "ns",
            "range": "± 29.768130304808572"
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
        "date": 1798555818717,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 607.2249658448355,
            "unit": "ns",
            "range": "± 4.924150995227498"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 660.1567044939313,
            "unit": "ns",
            "range": "± 4.683826747023348"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 653.6963263920376,
            "unit": "ns",
            "range": "± 5.627192624369654"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 51711.44760366587,
            "unit": "ns",
            "range": "± 230.42088502385485"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 50502.353942871094,
            "unit": "ns",
            "range": "± 256.9248322182401"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 11570.587459019252,
            "unit": "ns",
            "range": "± 47.96153239009459"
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
        "date": 1798568210352,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 836.4107595590444,
            "unit": "ns",
            "range": "± 2.8300646728134167"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 906.5236911773682,
            "unit": "ns",
            "range": "± 2.637681129390254"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 915.6195792516072,
            "unit": "ns",
            "range": "± 4.352956093649297"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 69078.50843098959,
            "unit": "ns",
            "range": "± 340.8667720812839"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 66931.43671123798,
            "unit": "ns",
            "range": "± 87.2702740363149"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 15951.406781005859,
            "unit": "ns",
            "range": "± 102.00787009761238"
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
        "date": 1798569766827,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 866.8403184254964,
            "unit": "ns",
            "range": "± 7.692209152358422"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 915.0752374649048,
            "unit": "ns",
            "range": "± 8.622854512678174"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 953.5308747609456,
            "unit": "ns",
            "range": "± 8.309184981835768"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 74153.08364432199,
            "unit": "ns",
            "range": "± 253.87613584104378"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 73743.64348144531,
            "unit": "ns",
            "range": "± 489.5672160231152"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 17753.795896257674,
            "unit": "ns",
            "range": "± 78.18099797199723"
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
        "date": 1798579474495,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_NoPipeline",
            "value": 858.6372113545735,
            "unit": "ns",
            "range": "± 5.7261879957463835"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_OnePipeline",
            "value": 984.660044670105,
            "unit": "ns",
            "range": "± 12.02529591501731"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Get_ThreePipelines",
            "value": 985.5480067389352,
            "unit": "ns",
            "range": "± 3.6372086692804073"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Send",
            "value": 79754.22986857097,
            "unit": "ns",
            "range": "± 98.05550063994201"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_Stream",
            "value": 74928.38989257812,
            "unit": "ns",
            "range": "± 118.8733068092016"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.SendBenchmarks.Query_SendPage",
            "value": 17738.165409342448,
            "unit": "ns",
            "range": "± 88.88609539802876"
          }
        ]
      }
    ]
  }
}