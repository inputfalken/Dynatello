window.BENCHMARK_DATA = {
  "lastUpdate": 1798579443648,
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
        "date": 1798291350197,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 10832.069002278646,
            "unit": "ns",
            "range": "± 79.36526681569103"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 10818.197029622395,
            "unit": "ns",
            "range": "± 87.09310800384122"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 11810.628021240234,
            "unit": "ns",
            "range": "± 71.93864069386952"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16293.620661808895,
            "unit": "ns",
            "range": "± 57.74157691700818"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 16185.031775841346,
            "unit": "ns",
            "range": "± 88.309996561666"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 26135.63859675481,
            "unit": "ns",
            "range": "± 245.48743644323127"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 125421.76990685097,
            "unit": "ns",
            "range": "± 729.6712739678543"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 127235.39167668269,
            "unit": "ns",
            "range": "± 1589.0779189947295"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 271266.88434709824,
            "unit": "ns",
            "range": "± 2709.433261300734"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 13171.380934495191,
            "unit": "ns",
            "range": "± 57.715291098299566"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 12793.023990885416,
            "unit": "ns",
            "range": "± 46.8859153518021"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 24544.242506760816,
            "unit": "ns",
            "range": "± 90.77863354703501"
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
        "date": 1798412181733,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 16612.530814615886,
            "unit": "ns",
            "range": "± 177.54533193664741"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 17361.233276367188,
            "unit": "ns",
            "range": "± 174.15939030872605"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 19672.498238699776,
            "unit": "ns",
            "range": "± 111.54468423863342"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 27100.353219168526,
            "unit": "ns",
            "range": "± 153.3078898714387"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 26570.016751802883,
            "unit": "ns",
            "range": "± 116.22049222180935"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 50915.73655348558,
            "unit": "ns",
            "range": "± 422.1826458729149"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 173854.8731689453,
            "unit": "ns",
            "range": "± 876.7227203246072"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 176861.48325892858,
            "unit": "ns",
            "range": "± 797.235226406739"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 374433.1163504464,
            "unit": "ns",
            "range": "± 3105.30280377448"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 20835.521127554086,
            "unit": "ns",
            "range": "± 205.89049533534433"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 20902.573373647836,
            "unit": "ns",
            "range": "± 109.71382570056936"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 49222.69856144832,
            "unit": "ns",
            "range": "± 180.64211604920092"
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
        "date": 1798412647016,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 9510.068795340401,
            "unit": "ns",
            "range": "± 224.02163975012954"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 10013.115814208984,
            "unit": "ns",
            "range": "± 190.62498115622577"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 10176.55899658203,
            "unit": "ns",
            "range": "± 108.34684092818203"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 14457.899578592052,
            "unit": "ns",
            "range": "± 354.08283791242945"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 14500.037588266227,
            "unit": "ns",
            "range": "± 122.2989976649707"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20772.670379638672,
            "unit": "ns",
            "range": "± 540.185893958253"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 110446.39483173077,
            "unit": "ns",
            "range": "± 781.8666648597716"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 111976.43442563657,
            "unit": "ns",
            "range": "± 3037.679541468553"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 219401.7573939732,
            "unit": "ns",
            "range": "± 3423.5987534025494"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 10667.50283203125,
            "unit": "ns",
            "range": "± 167.07619448497783"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 10595.06700032552,
            "unit": "ns",
            "range": "± 158.76151369955082"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 19602.763452148436,
            "unit": "ns",
            "range": "± 290.00515207707696"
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
        "date": 1798412921760,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8718.403457641602,
            "unit": "ns",
            "range": "± 36.90511553344935"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8773.052394321987,
            "unit": "ns",
            "range": "± 62.571407672634365"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9910.103816441127,
            "unit": "ns",
            "range": "± 57.72720377293561"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13800.200605119977,
            "unit": "ns",
            "range": "± 33.913235687719286"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13528.298657226562,
            "unit": "ns",
            "range": "± 50.18274386446144"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20530.652001953124,
            "unit": "ns",
            "range": "± 86.8782127797706"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 109246.25948660714,
            "unit": "ns",
            "range": "± 168.4788021142379"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 113136.19245256696,
            "unit": "ns",
            "range": "± 233.7450386350825"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 220176.72233072916,
            "unit": "ns",
            "range": "± 559.1081101002762"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 11226.88364955357,
            "unit": "ns",
            "range": "± 71.7923127505985"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 10939.370763142904,
            "unit": "ns",
            "range": "± 16.903186096217024"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 21041.48888221154,
            "unit": "ns",
            "range": "± 72.23579823352529"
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
        "date": 1798413233088,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8525.36653489333,
            "unit": "ns",
            "range": "± 61.80079627188761"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8493.285239083427,
            "unit": "ns",
            "range": "± 62.50511104621228"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9392.666975911457,
            "unit": "ns",
            "range": "± 69.55248440395697"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13606.035051618304,
            "unit": "ns",
            "range": "± 35.35773926275687"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13652.886221078727,
            "unit": "ns",
            "range": "± 76.46500574555922"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20147.387369791668,
            "unit": "ns",
            "range": "± 321.00512766827205"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 107677.7013811384,
            "unit": "ns",
            "range": "± 747.6759228838765"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 111199.46114908854,
            "unit": "ns",
            "range": "± 1101.1781545320932"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 216106.25768229167,
            "unit": "ns",
            "range": "± 2509.4482848878124"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 11079.256774902344,
            "unit": "ns",
            "range": "± 34.41874778139194"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 10886.622519356864,
            "unit": "ns",
            "range": "± 34.16813595220941"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 21435.967049734933,
            "unit": "ns",
            "range": "± 163.1506296685579"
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
        "date": 1798419607986,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 16326.12421123798,
            "unit": "ns",
            "range": "± 181.73618525536793"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 16613.225792518027,
            "unit": "ns",
            "range": "± 147.2691173229968"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 19242.262363978796,
            "unit": "ns",
            "range": "± 116.64999968948621"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 26452.344046456474,
            "unit": "ns",
            "range": "± 126.6631696487652"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 27062.06944861779,
            "unit": "ns",
            "range": "± 262.26822233033465"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 50943.74624911221,
            "unit": "ns",
            "range": "± 1111.2510193072733"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 176968.11529947916,
            "unit": "ns",
            "range": "± 1109.7789162472682"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 175455.7765625,
            "unit": "ns",
            "range": "± 1059.8286627014866"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 384005.9393643466,
            "unit": "ns",
            "range": "± 14207.195284527455"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 21100.48689152644,
            "unit": "ns",
            "range": "± 106.18839625564416"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 20927.898043118992,
            "unit": "ns",
            "range": "± 147.46794271132075"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 48444.12196858724,
            "unit": "ns",
            "range": "± 182.79299830109608"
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
        "date": 1798465720288,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8028.161529541016,
            "unit": "ns",
            "range": "± 86.46218770387424"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 7912.514339192709,
            "unit": "ns",
            "range": "± 134.32988558632005"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 8672.863202263326,
            "unit": "ns",
            "range": "± 174.49725743276707"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 11833.817496163505,
            "unit": "ns",
            "range": "± 83.47201544668138"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 11642.470623309795,
            "unit": "ns",
            "range": "± 44.581534673471545"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 16743.44215611049,
            "unit": "ns",
            "range": "± 84.3452491859116"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 90408.58133951823,
            "unit": "ns",
            "range": "± 687.1023857627345"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 89609.8396484375,
            "unit": "ns",
            "range": "± 1455.1482158874612"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 187149.0147235577,
            "unit": "ns",
            "range": "± 2211.5013614070217"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 9423.902461460659,
            "unit": "ns",
            "range": "± 48.70387765204561"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 9354.601384089543,
            "unit": "ns",
            "range": "± 46.43350998690398"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 16906.775591169084,
            "unit": "ns",
            "range": "± 97.88108635879586"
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
        "date": 1798491573995,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 10609.418799767127,
            "unit": "ns",
            "range": "± 97.8292783028897"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 10529.659098307291,
            "unit": "ns",
            "range": "± 107.50329542728483"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 11869.557442801339,
            "unit": "ns",
            "range": "± 78.77338946486994"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16017.73729654948,
            "unit": "ns",
            "range": "± 113.98416841951457"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 16458.715228740984,
            "unit": "ns",
            "range": "± 75.9585324468705"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 25175.683890206474,
            "unit": "ns",
            "range": "± 260.9924023050943"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 128215.64295372597,
            "unit": "ns",
            "range": "± 416.3341261991699"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 126575.36746651786,
            "unit": "ns",
            "range": "± 943.2688190666992"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 268544.40504807694,
            "unit": "ns",
            "range": "± 3871.8102118823413"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 12891.80537109375,
            "unit": "ns",
            "range": "± 54.11542109475171"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 12518.559762137276,
            "unit": "ns",
            "range": "± 74.75333481932964"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 25438.519025530135,
            "unit": "ns",
            "range": "± 117.89738620312474"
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
        "date": 1798493170168,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 16456.270517202523,
            "unit": "ns",
            "range": "± 127.27811290484154"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 17650.844587053572,
            "unit": "ns",
            "range": "± 89.34131619449633"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 19668.35330636161,
            "unit": "ns",
            "range": "± 92.49739866375221"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 26897.04062906901,
            "unit": "ns",
            "range": "± 64.7016021598433"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 27570.419227013223,
            "unit": "ns",
            "range": "± 126.63500570023272"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 51743.88525390625,
            "unit": "ns",
            "range": "± 446.21989342590183"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 176259.05189732142,
            "unit": "ns",
            "range": "± 510.75437653245547"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 173046.08225661056,
            "unit": "ns",
            "range": "± 766.4428806641417"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 377590.56689453125,
            "unit": "ns",
            "range": "± 889.2592783206546"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 21663.62995793269,
            "unit": "ns",
            "range": "± 90.78828608298403"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 20923.309720552883,
            "unit": "ns",
            "range": "± 114.05811371240769"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 50909.50153459822,
            "unit": "ns",
            "range": "± 212.66468257159002"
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
        "date": 1798493488618,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8895.291170247396,
            "unit": "ns",
            "range": "± 38.251677928410764"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8985.228612263998,
            "unit": "ns",
            "range": "± 26.53494228054362"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9995.931854248047,
            "unit": "ns",
            "range": "± 27.035183573674193"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13714.75313626803,
            "unit": "ns",
            "range": "± 42.1065764673976"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13727.161743164062,
            "unit": "ns",
            "range": "± 54.81060617742722"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20780.423148018974,
            "unit": "ns",
            "range": "± 86.58066859799435"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 110854.40211838942,
            "unit": "ns",
            "range": "± 147.92947497445218"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 111367.31480189732,
            "unit": "ns",
            "range": "± 952.0732477748115"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 219192.6875,
            "unit": "ns",
            "range": "± 664.3866349578014"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 11070.614794921876,
            "unit": "ns",
            "range": "± 59.57512828960299"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 11108.67032368978,
            "unit": "ns",
            "range": "± 31.67854752498169"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 21435.678606305803,
            "unit": "ns",
            "range": "± 71.83978662753088"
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
        "date": 1798555514713,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8810.615073067802,
            "unit": "ns",
            "range": "± 27.74114245538797"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8872.276409442607,
            "unit": "ns",
            "range": "± 72.06469766507243"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9671.10956280048,
            "unit": "ns",
            "range": "± 63.11761652103195"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13635.548366001674,
            "unit": "ns",
            "range": "± 37.61092237498734"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13872.259256998697,
            "unit": "ns",
            "range": "± 12.418714384678266"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20521.635131835938,
            "unit": "ns",
            "range": "± 171.9163917046672"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 112421.81184895833,
            "unit": "ns",
            "range": "± 765.7685285021935"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 113796.93938337054,
            "unit": "ns",
            "range": "± 108.53101567597193"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 221610.2498372396,
            "unit": "ns",
            "range": "± 510.96617809402323"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 11197.702532087054,
            "unit": "ns",
            "range": "± 41.277194867192534"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 10977.429584209736,
            "unit": "ns",
            "range": "± 27.635758690107938"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 21391.869733537947,
            "unit": "ns",
            "range": "± 132.5768500192867"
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
        "date": 1798555762167,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 10666.96107700893,
            "unit": "ns",
            "range": "± 104.55271798741559"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 10724.801068987164,
            "unit": "ns",
            "range": "± 96.48061016678923"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 11612.035618373326,
            "unit": "ns",
            "range": "± 125.26541506285668"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 15899.260465494792,
            "unit": "ns",
            "range": "± 62.81158451884467"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 16210.526448567709,
            "unit": "ns",
            "range": "± 49.47614325299335"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 25747.063982282365,
            "unit": "ns",
            "range": "± 147.39751157647729"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 126101.0487467448,
            "unit": "ns",
            "range": "± 463.85942843717424"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 124762.45438058036,
            "unit": "ns",
            "range": "± 536.5189767269065"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 268212.0069754464,
            "unit": "ns",
            "range": "± 1522.9190003074668"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 13088.593994140625,
            "unit": "ns",
            "range": "± 146.84283975115244"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 12586.445263671874,
            "unit": "ns",
            "range": "± 99.16388509389762"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 24479.387015206474,
            "unit": "ns",
            "range": "± 390.8967089398287"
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
        "date": 1798568190735,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8651.175006573018,
            "unit": "ns",
            "range": "± 78.54339104157602"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8241.358252892127,
            "unit": "ns",
            "range": "± 21.512974060020174"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9664.359071928879,
            "unit": "ns",
            "range": "± 282.31279805890466"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13766.529325045072,
            "unit": "ns",
            "range": "± 29.36289507673641"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13473.864971454326,
            "unit": "ns",
            "range": "± 34.07710291089142"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20232.896484375,
            "unit": "ns",
            "range": "± 179.72519359342286"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 108465.74934895833,
            "unit": "ns",
            "range": "± 278.38072978367313"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 113211.76360212054,
            "unit": "ns",
            "range": "± 527.7196713645777"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 218681.96809895834,
            "unit": "ns",
            "range": "± 1849.8959473696273"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 11015.248131385217,
            "unit": "ns",
            "range": "± 38.81716000132432"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 10885.706333705357,
            "unit": "ns",
            "range": "± 26.76562914309891"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 21212.421036783853,
            "unit": "ns",
            "range": "± 203.99190847842416"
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
        "date": 1798569731858,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 8765.571145193917,
            "unit": "ns",
            "range": "± 68.18508146212923"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 8668.122205461774,
            "unit": "ns",
            "range": "± 32.30657644075327"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 9696.200524902344,
            "unit": "ns",
            "range": "± 25.807936485142804"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 13708.804896763393,
            "unit": "ns",
            "range": "± 71.70360152356768"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 13772.067523662861,
            "unit": "ns",
            "range": "± 92.34292191951798"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 20480.886848958333,
            "unit": "ns",
            "range": "± 341.75402102938574"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 108657.70514787946,
            "unit": "ns",
            "range": "± 539.7757053669299"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 112044.68388097426,
            "unit": "ns",
            "range": "± 2178.058175751116"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 217024.27357700892,
            "unit": "ns",
            "range": "± 2586.8282023155616"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 10979.690791829427,
            "unit": "ns",
            "range": "± 27.595847574277023"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 11007.100668770927,
            "unit": "ns",
            "range": "± 85.16035366556233"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 20974.36465018136,
            "unit": "ns",
            "range": "± 95.89773574081296"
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
        "date": 1798579442923,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Delete",
            "value": 10778.167311448316,
            "unit": "ns",
            "range": "± 77.30252880778148"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Delete",
            "value": 10723.703786214193,
            "unit": "ns",
            "range": "± 41.05019805997446"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Delete",
            "value": 11713.971520057092,
            "unit": "ns",
            "range": "± 49.138381494101175"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Get",
            "value": 16315.098002115885,
            "unit": "ns",
            "range": "± 55.76226766441141"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Get",
            "value": 15733.703709193638,
            "unit": "ns",
            "range": "± 247.910181918881"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Get",
            "value": 26316.093973795574,
            "unit": "ns",
            "range": "± 115.44728798159689"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Query",
            "value": 125342.25458233173,
            "unit": "ns",
            "range": "± 408.4637146904447"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Query",
            "value": 127771.154296875,
            "unit": "ns",
            "range": "± 1317.435866370341"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Query",
            "value": 264612.5,
            "unit": "ns",
            "range": "± 1373.9160082918474"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Save",
            "value": 12998.04625592913,
            "unit": "ns",
            "range": "± 124.27440584082801"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.HandWritten_Save",
            "value": 12839.475594656808,
            "unit": "ns",
            "range": "± 25.44401007871527"
          },
          {
            "name": "Dynatello.Benchmarks.Benchmarks.ComparisonBenchmarks.Amazon_Save",
            "value": 26095.34748186384,
            "unit": "ns",
            "range": "± 218.82936509935615"
          }
        ]
      }
    ]
  }
}