window.BENCHMARK_DATA = {
  "lastUpdate": 1798579610396,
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
        "date": 1798290158574,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 111.5484906077385,
            "unit": "ns",
            "range": "± 1.0923876946189335"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 104.59804824682382,
            "unit": "ns",
            "range": "± 0.7174395131978237"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 106.4693216910729,
            "unit": "ns",
            "range": "± 1.822904278068051"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 103.9397212545077,
            "unit": "ns",
            "range": "± 1.349560520689525"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1081.9729438781737,
            "unit": "ns",
            "range": "± 11.516439032473071"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 988.9078127997262,
            "unit": "ns",
            "range": "± 13.948297792423258"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 308.8243838628133,
            "unit": "ns",
            "range": "± 2.596035631888282"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 248.23157075246175,
            "unit": "ns",
            "range": "± 3.1533792583016225"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 320.02464495386397,
            "unit": "ns",
            "range": "± 4.635416026169919"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 244.8304989496867,
            "unit": "ns",
            "range": "± 2.0491666229045564"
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
        "date": 1798291586715,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 118.8784714460373,
            "unit": "ns",
            "range": "± 2.7966324386709323"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 110.16698545109142,
            "unit": "ns",
            "range": "± 4.8523573191352884"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 109.91359620332717,
            "unit": "ns",
            "range": "± 3.032699621118523"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 101.5976814941356,
            "unit": "ns",
            "range": "± 3.604838406502121"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 970.4447344050687,
            "unit": "ns",
            "range": "± 19.285445789541917"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 841.9179234769609,
            "unit": "ns",
            "range": "± 27.76724087748942"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 294.70531151692074,
            "unit": "ns",
            "range": "± 7.638734765861861"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 230.07900484970637,
            "unit": "ns",
            "range": "± 6.550512411964137"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 334.3950346765064,
            "unit": "ns",
            "range": "± 7.799902018834548"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 231.00394474832635,
            "unit": "ns",
            "range": "± 4.988406237204497"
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
        "date": 1798412508078,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 99.69603329896927,
            "unit": "ns",
            "range": "± 3.4907672861608923"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 116.37727487881979,
            "unit": "ns",
            "range": "± 1.4956680345761038"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 103.86918974190615,
            "unit": "ns",
            "range": "± 5.870721840048563"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 95.0066241433746,
            "unit": "ns",
            "range": "± 2.0711850196028605"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 860.1119956289019,
            "unit": "ns",
            "range": "± 8.627603616907415"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 780.2784349001371,
            "unit": "ns",
            "range": "± 12.388377322276176"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 261.63068475723264,
            "unit": "ns",
            "range": "± 4.2184270320552555"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 205.5845579147339,
            "unit": "ns",
            "range": "± 3.5927682302306088"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 287.88703233545476,
            "unit": "ns",
            "range": "± 10.693651331985588"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 213.23149862187975,
            "unit": "ns",
            "range": "± 12.238481521127575"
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
        "date": 1798412778704,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 110.80252137092444,
            "unit": "ns",
            "range": "± 0.6482615588948185"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 105.16488759915033,
            "unit": "ns",
            "range": "± 1.5463795382960739"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 103.36140286922455,
            "unit": "ns",
            "range": "± 1.1299471431041135"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 99.17705607016882,
            "unit": "ns",
            "range": "± 0.9546704323652566"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1121.928953297933,
            "unit": "ns",
            "range": "± 10.450334119113363"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 951.2134792963664,
            "unit": "ns",
            "range": "± 16.84696523419458"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 295.6613958358765,
            "unit": "ns",
            "range": "± 2.412926755898049"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 233.46084645589193,
            "unit": "ns",
            "range": "± 2.304897160818478"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 321.15569219589236,
            "unit": "ns",
            "range": "± 2.275140968337914"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 231.1913535753886,
            "unit": "ns",
            "range": "± 1.7378989114006194"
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
        "date": 1798413080177,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 90.69340232322956,
            "unit": "ns",
            "range": "± 2.663680707287155"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 76.79886955306644,
            "unit": "ns",
            "range": "± 1.8619698151948192"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 79.27788748059955,
            "unit": "ns",
            "range": "± 2.259871944120851"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 72.50755562164166,
            "unit": "ns",
            "range": "± 2.0704387130524706"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 660.143005490303,
            "unit": "ns",
            "range": "± 13.01019232447975"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 626.3156920750936,
            "unit": "ns",
            "range": "± 11.340553405830974"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 201.38721791903177,
            "unit": "ns",
            "range": "± 2.3375703552946767"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 154.19017643928527,
            "unit": "ns",
            "range": "± 2.20832799400909"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 226.79197822298323,
            "unit": "ns",
            "range": "± 2.6685825609411413"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 174.96344033877054,
            "unit": "ns",
            "range": "± 1.7106724799118314"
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
        "date": 1798413388077,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 96.40476425737143,
            "unit": "ns",
            "range": "± 1.8204456297255631"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 89.1851715360369,
            "unit": "ns",
            "range": "± 1.207607400815519"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 87.72714555760224,
            "unit": "ns",
            "range": "± 3.5428987634108324"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 84.81874338218144,
            "unit": "ns",
            "range": "± 1.043278601994626"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 847.3634713490804,
            "unit": "ns",
            "range": "± 8.016746114471031"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 732.8025744756063,
            "unit": "ns",
            "range": "± 17.048758417188974"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 251.20215083085574,
            "unit": "ns",
            "range": "± 2.2535568090958793"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 198.66624007225036,
            "unit": "ns",
            "range": "± 2.321720326211516"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 270.1268109877904,
            "unit": "ns",
            "range": "± 6.808834876837267"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 207.6641980012258,
            "unit": "ns",
            "range": "± 1.950276532642022"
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
        "date": 1798419712318,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 153.64749443531036,
            "unit": "ns",
            "range": "± 1.732379108672376"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 130.87302483831132,
            "unit": "ns",
            "range": "± 1.494454132482028"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 134.0661945660909,
            "unit": "ns",
            "range": "± 1.3124854755971886"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 126.55682106018067,
            "unit": "ns",
            "range": "± 2.1972432380164046"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1146.6736530303956,
            "unit": "ns",
            "range": "± 6.247391874452753"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 998.193268585205,
            "unit": "ns",
            "range": "± 5.825368598020364"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 353.0091052691142,
            "unit": "ns",
            "range": "± 0.9813913844679061"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 276.96855522791543,
            "unit": "ns",
            "range": "± 0.7501313436419461"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 387.5912355014256,
            "unit": "ns",
            "range": "± 1.2330410325848016"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 302.9866406576974,
            "unit": "ns",
            "range": "± 0.9600874394912239"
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
        "date": 1798465871979,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 134.2832004547119,
            "unit": "ns",
            "range": "± 3.0070731141147293"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 116.79245625336965,
            "unit": "ns",
            "range": "± 0.8194242203694015"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 116.20809768040975,
            "unit": "ns",
            "range": "± 1.2830515955479265"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 113.23522771596909,
            "unit": "ns",
            "range": "± 2.6585757860672254"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1113.9090215138026,
            "unit": "ns",
            "range": "± 4.537068066786488"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 1045.7581672668457,
            "unit": "ns",
            "range": "± 3.3595441120612946"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 327.74068654378254,
            "unit": "ns",
            "range": "± 2.004042535225282"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 269.4183051109314,
            "unit": "ns",
            "range": "± 4.406381374150611"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 340.5928797403971,
            "unit": "ns",
            "range": "± 3.048338098525028"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 951.9816515604655,
            "unit": "ns",
            "range": "± 6.176231896787769"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 270.8938692410787,
            "unit": "ns",
            "range": "± 1.6246208411151126"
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
        "date": 1798491755750,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 71.6787134885788,
            "unit": "ns",
            "range": "± 1.7002914547655796"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 66.8398266248405,
            "unit": "ns",
            "range": "± 2.147260118567219"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 68.6411055782262,
            "unit": "ns",
            "range": "± 2.2884465399267664"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 64.23848060632156,
            "unit": "ns",
            "range": "± 2.900404769769723"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 551.9369980948312,
            "unit": "ns",
            "range": "± 5.399526547439241"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 538.1124005684486,
            "unit": "ns",
            "range": "± 14.218640172155956"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 167.43886528696333,
            "unit": "ns",
            "range": "± 2.0642126432953827"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 132.79522897402447,
            "unit": "ns",
            "range": "± 2.2728009473200856"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 178.12090967251703,
            "unit": "ns",
            "range": "± 2.606130678756147"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 473.15548975327437,
            "unit": "ns",
            "range": "± 9.65064652336728"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 142.3581125282106,
            "unit": "ns",
            "range": "± 3.3322804359817306"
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
        "date": 1798493329791,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 74.51922473311424,
            "unit": "ns",
            "range": "± 0.7453291421712126"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 66.27743269358912,
            "unit": "ns",
            "range": "± 2.047946712605866"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 69.54929838509395,
            "unit": "ns",
            "range": "± 2.0909362171284966"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 59.58646550987448,
            "unit": "ns",
            "range": "± 2.6491216268020272"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 571.2710716610864,
            "unit": "ns",
            "range": "± 20.645636495343748"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 562.6016509873526,
            "unit": "ns",
            "range": "± 5.919446575392116"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 164.73425681774432,
            "unit": "ns",
            "range": "± 0.9961846684115001"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 123.18062167167663,
            "unit": "ns",
            "range": "± 2.224806773562887"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 171.47632783253988,
            "unit": "ns",
            "range": "± 3.1706539772079716"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 461.2406588236491,
            "unit": "ns",
            "range": "± 4.383617220034706"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 131.77513223034995,
            "unit": "ns",
            "range": "± 1.122221766136195"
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
        "date": 1798493798361,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 102.7274550318718,
            "unit": "ns",
            "range": "± 6.654501259376984"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 80.04826670090357,
            "unit": "ns",
            "range": "± 1.111387572412104"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 85.27328065633773,
            "unit": "ns",
            "range": "± 0.8745639947037788"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 84.02001260859626,
            "unit": "ns",
            "range": "± 1.0805613341481861"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 763.3777700424195,
            "unit": "ns",
            "range": "± 9.629270344078282"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 703.2884204228719,
            "unit": "ns",
            "range": "± 9.208631342360714"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 223.03610192934673,
            "unit": "ns",
            "range": "± 4.156820362474885"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 182.42667276064554,
            "unit": "ns",
            "range": "± 3.1509087175315464"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 247.5991199175517,
            "unit": "ns",
            "range": "± 3.1195841854281476"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 598.310815302531,
            "unit": "ns",
            "range": "± 4.6535243109805045"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 214.59334929148355,
            "unit": "ns",
            "range": "± 10.892719219623935"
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
        "date": 1798555636080,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 132.3230468697018,
            "unit": "ns",
            "range": "± 4.530322065308461"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 116.77377340197563,
            "unit": "ns",
            "range": "± 2.314347316328924"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 119.29813158512115,
            "unit": "ns",
            "range": "± 1.3580264839472407"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 115.51192672436053,
            "unit": "ns",
            "range": "± 3.259224748108842"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1022.5878088814871,
            "unit": "ns",
            "range": "± 10.962316256855106"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 965.1453955723689,
            "unit": "ns",
            "range": "± 7.364846137021177"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 321.1135840075357,
            "unit": "ns",
            "range": "± 3.5888285703650915"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 256.6943167686462,
            "unit": "ns",
            "range": "± 4.403043652126166"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 350.1934048016866,
            "unit": "ns",
            "range": "± 5.619475600699566"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 858.2479116576059,
            "unit": "ns",
            "range": "± 9.512269055676246"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 276.4532463709513,
            "unit": "ns",
            "range": "± 4.713514524039702"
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
        "date": 1798555997269,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 88.623396076262,
            "unit": "ns",
            "range": "± 1.4673926314937606"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 83.58343539635341,
            "unit": "ns",
            "range": "± 0.6575439938274552"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 87.29648224626268,
            "unit": "ns",
            "range": "± 2.938273463688997"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 82.10727664402553,
            "unit": "ns",
            "range": "± 0.4745585286633361"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 731.8144494570219,
            "unit": "ns",
            "range": "± 10.683718929539268"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 665.6619985444205,
            "unit": "ns",
            "range": "± 11.119945289188555"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 224.67612119154498,
            "unit": "ns",
            "range": "± 5.55919223426519"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 186.9907008772311,
            "unit": "ns",
            "range": "± 4.769392471213799"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 252.42374675924128,
            "unit": "ns",
            "range": "± 5.9940402056104345"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 612.217994639748,
            "unit": "ns",
            "range": "± 13.512525272728062"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 200.6625535984834,
            "unit": "ns",
            "range": "± 5.1551629116766815"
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
        "date": 1798568361766,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 140.99789140142244,
            "unit": "ns",
            "range": "± 4.207285481664771"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 123.26061055395338,
            "unit": "ns",
            "range": "± 2.6631654946770142"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 123.02280026163373,
            "unit": "ns",
            "range": "± 4.193046137271443"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 119.3020749943597,
            "unit": "ns",
            "range": "± 1.7386455301266353"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1031.5745504470099,
            "unit": "ns",
            "range": "± 23.74951129715269"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 952.945007850384,
            "unit": "ns",
            "range": "± 27.013835422760824"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 311.8394900490256,
            "unit": "ns",
            "range": "± 6.106476400313807"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 246.32129315407045,
            "unit": "ns",
            "range": "± 7.648194024578606"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 343.87317728996277,
            "unit": "ns",
            "range": "± 8.487637150810949"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 792.4698029200237,
            "unit": "ns",
            "range": "± 10.039662606007598"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 259.87509113809335,
            "unit": "ns",
            "range": "± 5.770776245962994"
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
        "date": 1798570011779,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 110.29412441934858,
            "unit": "ns",
            "range": "± 3.6428309244965966"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 98.9526276787122,
            "unit": "ns",
            "range": "± 1.814949616905755"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 103.43309364159902,
            "unit": "ns",
            "range": "± 5.312825670519849"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 102.24346695407745,
            "unit": "ns",
            "range": "± 3.199490742586086"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 865.6821564265659,
            "unit": "ns",
            "range": "± 9.100253065705644"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 837.3080863952637,
            "unit": "ns",
            "range": "± 9.99013785392824"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 276.8463013853346,
            "unit": "ns",
            "range": "± 1.8356195136055478"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 234.57901027569403,
            "unit": "ns",
            "range": "± 0.7333306240349807"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 312.9626569747925,
            "unit": "ns",
            "range": "± 1.4439364090490507"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 670.4414560454233,
            "unit": "ns",
            "range": "± 2.210981566898965"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 249.21071694691975,
            "unit": "ns",
            "range": "± 4.207138537415226"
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
        "date": 1798579609684,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Delete",
            "value": 112.95017796754837,
            "unit": "ns",
            "range": "± 0.6989107882700001"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Delete",
            "value": 97.32274136940639,
            "unit": "ns",
            "range": "± 1.1225119869413087"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Get",
            "value": 99.13175789117813,
            "unit": "ns",
            "range": "± 0.7699913048245794"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Get",
            "value": 95.84061184951237,
            "unit": "ns",
            "range": "± 0.33914534593342244"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Put",
            "value": 1038.3860424757004,
            "unit": "ns",
            "range": "± 19.652054746918715"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Put",
            "value": 916.3576177597046,
            "unit": "ns",
            "range": "± 6.312066491324068"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Query",
            "value": 292.4806489263262,
            "unit": "ns",
            "range": "± 0.8842850830424657"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Query",
            "value": 245.84053528308868,
            "unit": "ns",
            "range": "± 1.6151602267511378"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update",
            "value": 305.9238291104635,
            "unit": "ns",
            "range": "± 1.3905176568685012"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.Update_FromArgument",
            "value": 848.6251498858134,
            "unit": "ns",
            "range": "± 1.2262733808990642"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.RequestBenchmarks.HandWritten_Update",
            "value": 227.61292227676935,
            "unit": "ns",
            "range": "± 1.9587826262846173"
          }
        ]
      }
    ]
  }
}