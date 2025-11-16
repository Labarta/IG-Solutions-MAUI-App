; ModuleID = 'marshal_methods.armeabi-v7a.ll'
source_filename = "marshal_methods.armeabi-v7a.ll"
target datalayout = "e-m:e-p:32:32-Fi8-i64:64-v128:64:128-a:0:32-n32-S64"
target triple = "armv7-unknown-linux-android21"

%struct.MarshalMethodName = type {
	i64, ; uint64_t id
	ptr ; char* name
}

%struct.MarshalMethodsManagedClass = type {
	i32, ; uint32_t token
	ptr ; MonoClass klass
}

@assembly_image_cache = dso_local local_unnamed_addr global [129 x ptr] zeroinitializer, align 4

; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = dso_local local_unnamed_addr constant [258 x i32] [
	i32 42639949, ; 0: System.Threading.Thread => 0x28aa24d => 120
	i32 67008169, ; 1: zh-Hant\Microsoft.Maui.Controls.resources => 0x3fe76a9 => 33
	i32 72070932, ; 2: Microsoft.Maui.Graphics.dll => 0x44bb714 => 54
	i32 98325684, ; 3: Microsoft.Extensions.Diagnostics.Abstractions => 0x5dc54b4 => 44
	i32 117431740, ; 4: System.Runtime.InteropServices => 0x6ffddbc => 112
	i32 165246403, ; 5: Xamarin.AndroidX.Collection.dll => 0x9d975c3 => 61
	i32 182336117, ; 6: Xamarin.AndroidX.SwipeRefreshLayout.dll => 0xade3a75 => 80
	i32 195452805, ; 7: vi/Microsoft.Maui.Controls.resources.dll => 0xba65f85 => 30
	i32 199333315, ; 8: zh-HK/Microsoft.Maui.Controls.resources.dll => 0xbe195c3 => 31
	i32 205061960, ; 9: System.ComponentModel => 0xc38ff48 => 95
	i32 221958352, ; 10: Microsoft.Extensions.Diagnostics.dll => 0xd3ad0d0 => 43
	i32 277295747, ; 11: Refit.HttpClientFactory => 0x10873283 => 56
	i32 280992041, ; 12: cs/Microsoft.Maui.Controls.resources.dll => 0x10bf9929 => 2
	i32 291275502, ; 13: Microsoft.Extensions.Http.dll => 0x115c82ee => 45
	i32 317674968, ; 14: vi\Microsoft.Maui.Controls.resources => 0x12ef55d8 => 30
	i32 318968648, ; 15: Xamarin.AndroidX.Activity.dll => 0x13031348 => 57
	i32 336156722, ; 16: ja/Microsoft.Maui.Controls.resources.dll => 0x14095832 => 15
	i32 342366114, ; 17: Xamarin.AndroidX.Lifecycle.Common => 0x146817a2 => 68
	i32 356389973, ; 18: it/Microsoft.Maui.Controls.resources.dll => 0x153e1455 => 14
	i32 379916513, ; 19: System.Threading.Thread.dll => 0x16a510e1 => 120
	i32 385762202, ; 20: System.Memory.dll => 0x16fe439a => 103
	i32 395744057, ; 21: _Microsoft.Android.Resource.Designer => 0x17969339 => 34
	i32 435591531, ; 22: sv/Microsoft.Maui.Controls.resources.dll => 0x19f6996b => 26
	i32 442565967, ; 23: System.Collections => 0x1a61054f => 92
	i32 450948140, ; 24: Xamarin.AndroidX.Fragment.dll => 0x1ae0ec2c => 67
	i32 456227837, ; 25: System.Web.HttpUtility.dll => 0x1b317bfd => 122
	i32 459347974, ; 26: System.Runtime.Serialization.Primitives.dll => 0x1b611806 => 114
	i32 469710990, ; 27: System.dll => 0x1bff388e => 124
	i32 498788369, ; 28: System.ObjectModel => 0x1dbae811 => 109
	i32 500358224, ; 29: id/Microsoft.Maui.Controls.resources.dll => 0x1dd2dc50 => 13
	i32 503918385, ; 30: fi/Microsoft.Maui.Controls.resources.dll => 0x1e092f31 => 7
	i32 513247710, ; 31: Microsoft.Extensions.Primitives.dll => 0x1e9789de => 49
	i32 539058512, ; 32: Microsoft.Extensions.Logging => 0x20216150 => 46
	i32 592146354, ; 33: pt-BR/Microsoft.Maui.Controls.resources.dll => 0x234b6fb2 => 21
	i32 597488923, ; 34: CommunityToolkit.Maui => 0x239cf51b => 35
	i32 627609679, ; 35: Xamarin.AndroidX.CustomView => 0x2568904f => 65
	i32 627931235, ; 36: nl\Microsoft.Maui.Controls.resources => 0x256d7863 => 19
	i32 662205335, ; 37: System.Text.Encodings.Web.dll => 0x27787397 => 117
	i32 672442732, ; 38: System.Collections.Concurrent => 0x2814a96c => 88
	i32 688181140, ; 39: ca/Microsoft.Maui.Controls.resources.dll => 0x2904cf94 => 1
	i32 706645707, ; 40: ko/Microsoft.Maui.Controls.resources.dll => 0x2a1e8ecb => 16
	i32 709557578, ; 41: de/Microsoft.Maui.Controls.resources.dll => 0x2a4afd4a => 4
	i32 722857257, ; 42: System.Runtime.Loader.dll => 0x2b15ed29 => 113
	i32 759454413, ; 43: System.Net.Requests => 0x2d445acd => 107
	i32 775507847, ; 44: System.IO.Compression => 0x2e394f87 => 100
	i32 777317022, ; 45: sk\Microsoft.Maui.Controls.resources => 0x2e54ea9e => 25
	i32 789151979, ; 46: Microsoft.Extensions.Options => 0x2f0980eb => 48
	i32 823281589, ; 47: System.Private.Uri.dll => 0x311247b5 => 110
	i32 830298997, ; 48: System.IO.Compression.Brotli => 0x317d5b75 => 99
	i32 878954865, ; 49: System.Net.Http.Json => 0x3463c971 => 104
	i32 904024072, ; 50: System.ComponentModel.Primitives.dll => 0x35e25008 => 93
	i32 908337989, ; 51: Refit => 0x36242345 => 55
	i32 926902833, ; 52: tr/Microsoft.Maui.Controls.resources.dll => 0x373f6a31 => 28
	i32 966729478, ; 53: Xamarin.Google.Crypto.Tink.Android => 0x399f1f06 => 84
	i32 967690846, ; 54: Xamarin.AndroidX.Lifecycle.Common.dll => 0x39adca5e => 68
	i32 992768348, ; 55: System.Collections.dll => 0x3b2c715c => 92
	i32 1012816738, ; 56: Xamarin.AndroidX.SavedState.dll => 0x3c5e5b62 => 78
	i32 1028951442, ; 57: Microsoft.Extensions.DependencyInjection.Abstractions => 0x3d548d92 => 42
	i32 1029334545, ; 58: da/Microsoft.Maui.Controls.resources.dll => 0x3d5a6611 => 3
	i32 1035644815, ; 59: Xamarin.AndroidX.AppCompat => 0x3dbaaf8f => 58
	i32 1044663988, ; 60: System.Linq.Expressions.dll => 0x3e444eb4 => 101
	i32 1048992957, ; 61: Microsoft.Extensions.Diagnostics.Abstractions.dll => 0x3e865cbd => 44
	i32 1052210849, ; 62: Xamarin.AndroidX.Lifecycle.ViewModel.dll => 0x3eb776a1 => 70
	i32 1082857460, ; 63: System.ComponentModel.TypeConverter => 0x408b17f4 => 94
	i32 1084122840, ; 64: Xamarin.Kotlin.StdLib => 0x409e66d8 => 85
	i32 1098259244, ; 65: System => 0x41761b2c => 124
	i32 1118262833, ; 66: ko\Microsoft.Maui.Controls.resources => 0x42a75631 => 16
	i32 1122549021, ; 67: Refit.HttpClientFactory.dll => 0x42e8bd1d => 56
	i32 1168523401, ; 68: pt\Microsoft.Maui.Controls.resources => 0x45a64089 => 22
	i32 1178241025, ; 69: Xamarin.AndroidX.Navigation.Runtime.dll => 0x463a8801 => 75
	i32 1203215381, ; 70: pl/Microsoft.Maui.Controls.resources.dll => 0x47b79c15 => 20
	i32 1214827643, ; 71: CommunityToolkit.Mvvm => 0x4868cc7b => 38
	i32 1234928153, ; 72: nb/Microsoft.Maui.Controls.resources.dll => 0x499b8219 => 18
	i32 1260983243, ; 73: cs\Microsoft.Maui.Controls.resources => 0x4b2913cb => 2
	i32 1293217323, ; 74: Xamarin.AndroidX.DrawerLayout.dll => 0x4d14ee2b => 66
	i32 1324164729, ; 75: System.Linq => 0x4eed2679 => 102
	i32 1373134921, ; 76: zh-Hans\Microsoft.Maui.Controls.resources => 0x51d86049 => 32
	i32 1376866003, ; 77: Xamarin.AndroidX.SavedState => 0x52114ed3 => 78
	i32 1406073936, ; 78: Xamarin.AndroidX.CoordinatorLayout => 0x53cefc50 => 62
	i32 1430672901, ; 79: ar\Microsoft.Maui.Controls.resources => 0x55465605 => 0
	i32 1435222561, ; 80: Xamarin.Google.Crypto.Tink.Android.dll => 0x558bc221 => 84
	i32 1461004990, ; 81: es\Microsoft.Maui.Controls.resources => 0x57152abe => 6
	i32 1461234159, ; 82: System.Collections.Immutable.dll => 0x5718a9ef => 89
	i32 1462112819, ; 83: System.IO.Compression.dll => 0x57261233 => 100
	i32 1469204771, ; 84: Xamarin.AndroidX.AppCompat.AppCompatResources => 0x57924923 => 59
	i32 1470490898, ; 85: Microsoft.Extensions.Primitives => 0x57a5e912 => 49
	i32 1479771757, ; 86: System.Collections.Immutable => 0x5833866d => 89
	i32 1480492111, ; 87: System.IO.Compression.Brotli.dll => 0x583e844f => 99
	i32 1493001747, ; 88: hi/Microsoft.Maui.Controls.resources.dll => 0x58fd6613 => 10
	i32 1505131794, ; 89: Microsoft.Extensions.Http => 0x59b67d12 => 45
	i32 1514721132, ; 90: el/Microsoft.Maui.Controls.resources.dll => 0x5a48cf6c => 5
	i32 1543031311, ; 91: System.Text.RegularExpressions.dll => 0x5bf8ca0f => 119
	i32 1551623176, ; 92: sk/Microsoft.Maui.Controls.resources.dll => 0x5c7be408 => 25
	i32 1622152042, ; 93: Xamarin.AndroidX.Loader.dll => 0x60b0136a => 72
	i32 1624863272, ; 94: Xamarin.AndroidX.ViewPager2 => 0x60d97228 => 82
	i32 1634654947, ; 95: CommunityToolkit.Maui.Core.dll => 0x616edae3 => 36
	i32 1636350590, ; 96: Xamarin.AndroidX.CursorAdapter => 0x6188ba7e => 64
	i32 1639515021, ; 97: System.Net.Http.dll => 0x61b9038d => 105
	i32 1639986890, ; 98: System.Text.RegularExpressions => 0x61c036ca => 119
	i32 1657153582, ; 99: System.Runtime => 0x62c6282e => 115
	i32 1658251792, ; 100: Xamarin.Google.Android.Material.dll => 0x62d6ea10 => 83
	i32 1677501392, ; 101: System.Net.Primitives.dll => 0x63fca3d0 => 106
	i32 1679769178, ; 102: System.Security.Cryptography => 0x641f3e5a => 116
	i32 1729485958, ; 103: Xamarin.AndroidX.CardView.dll => 0x6715dc86 => 60
	i32 1736233607, ; 104: ro/Microsoft.Maui.Controls.resources.dll => 0x677cd287 => 23
	i32 1743415430, ; 105: ca\Microsoft.Maui.Controls.resources => 0x67ea6886 => 1
	i32 1763938596, ; 106: System.Diagnostics.TraceSource.dll => 0x69239124 => 98
	i32 1766324549, ; 107: Xamarin.AndroidX.SwipeRefreshLayout => 0x6947f945 => 80
	i32 1770582343, ; 108: Microsoft.Extensions.Logging.dll => 0x6988f147 => 46
	i32 1780572499, ; 109: Mono.Android.Runtime.dll => 0x6a216153 => 127
	i32 1782862114, ; 110: ms\Microsoft.Maui.Controls.resources => 0x6a445122 => 17
	i32 1788241197, ; 111: Xamarin.AndroidX.Fragment => 0x6a96652d => 67
	i32 1793755602, ; 112: he\Microsoft.Maui.Controls.resources => 0x6aea89d2 => 9
	i32 1808609942, ; 113: Xamarin.AndroidX.Loader => 0x6bcd3296 => 72
	i32 1813058853, ; 114: Xamarin.Kotlin.StdLib.dll => 0x6c111525 => 85
	i32 1813201214, ; 115: Xamarin.Google.Android.Material => 0x6c13413e => 83
	i32 1818569960, ; 116: Xamarin.AndroidX.Navigation.UI.dll => 0x6c652ce8 => 76
	i32 1827911950, ; 117: InventarioFacturacion.Mobile => 0x6cf3b90e => 87
	i32 1828688058, ; 118: Microsoft.Extensions.Logging.Abstractions.dll => 0x6cff90ba => 47
	i32 1842015223, ; 119: uk/Microsoft.Maui.Controls.resources.dll => 0x6dcaebf7 => 29
	i32 1853025655, ; 120: sv\Microsoft.Maui.Controls.resources => 0x6e72ed77 => 26
	i32 1858542181, ; 121: System.Linq.Expressions => 0x6ec71a65 => 101
	i32 1875935024, ; 122: fr\Microsoft.Maui.Controls.resources => 0x6fd07f30 => 8
	i32 1910275211, ; 123: System.Collections.NonGeneric.dll => 0x71dc7c8b => 90
	i32 1961813231, ; 124: Xamarin.AndroidX.Security.SecurityCrypto.dll => 0x74eee4ef => 79
	i32 1968388702, ; 125: Microsoft.Extensions.Configuration.dll => 0x75533a5e => 39
	i32 2003115576, ; 126: el\Microsoft.Maui.Controls.resources => 0x77651e38 => 5
	i32 2019465201, ; 127: Xamarin.AndroidX.Lifecycle.ViewModel => 0x785e97f1 => 70
	i32 2025202353, ; 128: ar/Microsoft.Maui.Controls.resources.dll => 0x78b622b1 => 0
	i32 2045470958, ; 129: System.Private.Xml => 0x79eb68ee => 111
	i32 2055257422, ; 130: Xamarin.AndroidX.Lifecycle.LiveData.Core.dll => 0x7a80bd4e => 69
	i32 2057861558, ; 131: CommunityToolkit.Maui.Markup => 0x7aa879b6 => 37
	i32 2066184531, ; 132: de\Microsoft.Maui.Controls.resources => 0x7b277953 => 4
	i32 2070888862, ; 133: System.Diagnostics.TraceSource => 0x7b6f419e => 98
	i32 2079903147, ; 134: System.Runtime.dll => 0x7bf8cdab => 115
	i32 2090596640, ; 135: System.Numerics.Vectors => 0x7c9bf920 => 108
	i32 2127167465, ; 136: System.Console => 0x7ec9ffe9 => 96
	i32 2142473426, ; 137: System.Collections.Specialized => 0x7fb38cd2 => 91
	i32 2159891885, ; 138: Microsoft.Maui => 0x80bd55ad => 52
	i32 2169148018, ; 139: hu\Microsoft.Maui.Controls.resources => 0x814a9272 => 12
	i32 2181898931, ; 140: Microsoft.Extensions.Options.dll => 0x820d22b3 => 48
	i32 2192057212, ; 141: Microsoft.Extensions.Logging.Abstractions => 0x82a8237c => 47
	i32 2193016926, ; 142: System.ObjectModel.dll => 0x82b6c85e => 109
	i32 2201107256, ; 143: Xamarin.KotlinX.Coroutines.Core.Jvm.dll => 0x83323b38 => 86
	i32 2201231467, ; 144: System.Net.Http => 0x8334206b => 105
	i32 2207618523, ; 145: it\Microsoft.Maui.Controls.resources => 0x839595db => 14
	i32 2266799131, ; 146: Microsoft.Extensions.Configuration.Abstractions => 0x871c9c1b => 40
	i32 2270573516, ; 147: fr/Microsoft.Maui.Controls.resources.dll => 0x875633cc => 8
	i32 2279755925, ; 148: Xamarin.AndroidX.RecyclerView.dll => 0x87e25095 => 77
	i32 2303942373, ; 149: nb\Microsoft.Maui.Controls.resources => 0x89535ee5 => 18
	i32 2305521784, ; 150: System.Private.CoreLib.dll => 0x896b7878 => 125
	i32 2353062107, ; 151: System.Net.Primitives => 0x8c40e0db => 106
	i32 2368005991, ; 152: System.Xml.ReaderWriter.dll => 0x8d24e767 => 123
	i32 2371007202, ; 153: Microsoft.Extensions.Configuration => 0x8d52b2e2 => 39
	i32 2395872292, ; 154: id\Microsoft.Maui.Controls.resources => 0x8ece1c24 => 13
	i32 2401565422, ; 155: System.Web.HttpUtility => 0x8f24faee => 122
	i32 2427813419, ; 156: hi\Microsoft.Maui.Controls.resources => 0x90b57e2b => 10
	i32 2435356389, ; 157: System.Console.dll => 0x912896e5 => 96
	i32 2475788418, ; 158: Java.Interop.dll => 0x93918882 => 126
	i32 2480646305, ; 159: Microsoft.Maui.Controls => 0x93dba8a1 => 50
	i32 2550873716, ; 160: hr\Microsoft.Maui.Controls.resources => 0x980b3e74 => 11
	i32 2570120770, ; 161: System.Text.Encodings.Web => 0x9930ee42 => 117
	i32 2593496499, ; 162: pl\Microsoft.Maui.Controls.resources => 0x9a959db3 => 20
	i32 2605712449, ; 163: Xamarin.KotlinX.Coroutines.Core.Jvm => 0x9b500441 => 86
	i32 2617129537, ; 164: System.Private.Xml.dll => 0x9bfe3a41 => 111
	i32 2620871830, ; 165: Xamarin.AndroidX.CursorAdapter.dll => 0x9c375496 => 64
	i32 2626831493, ; 166: ja\Microsoft.Maui.Controls.resources => 0x9c924485 => 15
	i32 2663698177, ; 167: System.Runtime.Loader => 0x9ec4cf01 => 113
	i32 2732626843, ; 168: Xamarin.AndroidX.Activity => 0xa2e0939b => 57
	i32 2737747696, ; 169: Xamarin.AndroidX.AppCompat.AppCompatResources.dll => 0xa32eb6f0 => 59
	i32 2752995522, ; 170: pt-BR\Microsoft.Maui.Controls.resources => 0xa41760c2 => 21
	i32 2758225723, ; 171: Microsoft.Maui.Controls.Xaml => 0xa4672f3b => 51
	i32 2764765095, ; 172: Microsoft.Maui.dll => 0xa4caf7a7 => 52
	i32 2778768386, ; 173: Xamarin.AndroidX.ViewPager.dll => 0xa5a0a402 => 81
	i32 2785988530, ; 174: th\Microsoft.Maui.Controls.resources => 0xa60ecfb2 => 27
	i32 2801831435, ; 175: Microsoft.Maui.Graphics => 0xa7008e0b => 54
	i32 2806116107, ; 176: es/Microsoft.Maui.Controls.resources.dll => 0xa741ef0b => 6
	i32 2810250172, ; 177: Xamarin.AndroidX.CoordinatorLayout.dll => 0xa78103bc => 62
	i32 2831556043, ; 178: nl/Microsoft.Maui.Controls.resources.dll => 0xa8c61dcb => 19
	i32 2853208004, ; 179: Xamarin.AndroidX.ViewPager => 0xaa107fc4 => 81
	i32 2861189240, ; 180: Microsoft.Maui.Essentials => 0xaa8a4878 => 53
	i32 2868488919, ; 181: CommunityToolkit.Maui.Core => 0xaaf9aad7 => 36
	i32 2909740682, ; 182: System.Private.CoreLib => 0xad6f1e8a => 125
	i32 2916838712, ; 183: Xamarin.AndroidX.ViewPager2.dll => 0xaddb6d38 => 82
	i32 2919462931, ; 184: System.Numerics.Vectors.dll => 0xae037813 => 108
	i32 2959614098, ; 185: System.ComponentModel.dll => 0xb0682092 => 95
	i32 2978675010, ; 186: Xamarin.AndroidX.DrawerLayout => 0xb18af942 => 66
	i32 2987532451, ; 187: Xamarin.AndroidX.Security.SecurityCrypto => 0xb21220a3 => 79
	i32 3020703001, ; 188: Microsoft.Extensions.Diagnostics => 0xb40c4519 => 43
	i32 3038032645, ; 189: _Microsoft.Android.Resource.Designer.dll => 0xb514b305 => 34
	i32 3057625584, ; 190: Xamarin.AndroidX.Navigation.Common => 0xb63fa9f0 => 73
	i32 3059408633, ; 191: Mono.Android.Runtime => 0xb65adef9 => 127
	i32 3059793426, ; 192: System.ComponentModel.Primitives => 0xb660be12 => 93
	i32 3077302341, ; 193: hu/Microsoft.Maui.Controls.resources.dll => 0xb76be845 => 12
	i32 3178803400, ; 194: Xamarin.AndroidX.Navigation.Fragment.dll => 0xbd78b0c8 => 74
	i32 3220365878, ; 195: System.Threading => 0xbff2e236 => 121
	i32 3258312781, ; 196: Xamarin.AndroidX.CardView => 0xc235e84d => 60
	i32 3305363605, ; 197: fi\Microsoft.Maui.Controls.resources => 0xc503d895 => 7
	i32 3316684772, ; 198: System.Net.Requests.dll => 0xc5b097e4 => 107
	i32 3317135071, ; 199: Xamarin.AndroidX.CustomView.dll => 0xc5b776df => 65
	i32 3346324047, ; 200: Xamarin.AndroidX.Navigation.Runtime => 0xc774da4f => 75
	i32 3357674450, ; 201: ru\Microsoft.Maui.Controls.resources => 0xc8220bd2 => 24
	i32 3358260929, ; 202: System.Text.Json => 0xc82afec1 => 118
	i32 3362522851, ; 203: Xamarin.AndroidX.Core => 0xc86c06e3 => 63
	i32 3366347497, ; 204: Java.Interop => 0xc8a662e9 => 126
	i32 3374999561, ; 205: Xamarin.AndroidX.RecyclerView => 0xc92a6809 => 77
	i32 3381016424, ; 206: da\Microsoft.Maui.Controls.resources => 0xc9863768 => 3
	i32 3402775237, ; 207: CommunityToolkit.Maui.Markup.dll => 0xcad23ac5 => 37
	i32 3428513518, ; 208: Microsoft.Extensions.DependencyInjection.dll => 0xcc5af6ee => 41
	i32 3463511458, ; 209: hr/Microsoft.Maui.Controls.resources.dll => 0xce70fda2 => 11
	i32 3471940407, ; 210: System.ComponentModel.TypeConverter.dll => 0xcef19b37 => 94
	i32 3476120550, ; 211: Mono.Android => 0xcf3163e6 => 128
	i32 3479583265, ; 212: ru/Microsoft.Maui.Controls.resources.dll => 0xcf663a21 => 24
	i32 3484440000, ; 213: ro\Microsoft.Maui.Controls.resources => 0xcfb055c0 => 23
	i32 3485117614, ; 214: System.Text.Json.dll => 0xcfbaacae => 118
	i32 3580758918, ; 215: zh-HK\Microsoft.Maui.Controls.resources => 0xd56e0b86 => 31
	i32 3608519521, ; 216: System.Linq.dll => 0xd715a361 => 102
	i32 3641597786, ; 217: Xamarin.AndroidX.Lifecycle.LiveData.Core => 0xd90e5f5a => 69
	i32 3643446276, ; 218: tr\Microsoft.Maui.Controls.resources => 0xd92a9404 => 28
	i32 3643854240, ; 219: Xamarin.AndroidX.Navigation.Fragment => 0xd930cda0 => 74
	i32 3657292374, ; 220: Microsoft.Extensions.Configuration.Abstractions.dll => 0xd9fdda56 => 40
	i32 3672681054, ; 221: Mono.Android.dll => 0xdae8aa5e => 128
	i32 3697841164, ; 222: zh-Hant/Microsoft.Maui.Controls.resources.dll => 0xdc68940c => 33
	i32 3724971120, ; 223: Xamarin.AndroidX.Navigation.Common.dll => 0xde068c70 => 73
	i32 3737834244, ; 224: System.Net.Http.Json.dll => 0xdecad304 => 104
	i32 3748608112, ; 225: System.Diagnostics.DiagnosticSource => 0xdf6f3870 => 97
	i32 3786282454, ; 226: Xamarin.AndroidX.Collection => 0xe1ae15d6 => 61
	i32 3792276235, ; 227: System.Collections.NonGeneric => 0xe2098b0b => 90
	i32 3802395368, ; 228: System.Collections.Specialized.dll => 0xe2a3f2e8 => 91
	i32 3817368567, ; 229: CommunityToolkit.Maui.dll => 0xe3886bf7 => 35
	i32 3823082795, ; 230: System.Security.Cryptography.dll => 0xe3df9d2b => 116
	i32 3841636137, ; 231: Microsoft.Extensions.DependencyInjection.Abstractions.dll => 0xe4fab729 => 42
	i32 3849253459, ; 232: System.Runtime.InteropServices.dll => 0xe56ef253 => 112
	i32 3889960447, ; 233: zh-Hans/Microsoft.Maui.Controls.resources.dll => 0xe7dc15ff => 32
	i32 3896106733, ; 234: System.Collections.Concurrent.dll => 0xe839deed => 88
	i32 3896760992, ; 235: Xamarin.AndroidX.Core.dll => 0xe843daa0 => 63
	i32 3928044579, ; 236: System.Xml.ReaderWriter => 0xea213423 => 123
	i32 3931092270, ; 237: Xamarin.AndroidX.Navigation.UI => 0xea4fb52e => 76
	i32 3955647286, ; 238: Xamarin.AndroidX.AppCompat.dll => 0xebc66336 => 58
	i32 3980434154, ; 239: th/Microsoft.Maui.Controls.resources.dll => 0xed409aea => 27
	i32 3987592930, ; 240: he/Microsoft.Maui.Controls.resources.dll => 0xedadd6e2 => 9
	i32 4005963250, ; 241: InventarioFacturacion.Mobile.dll => 0xeec625f2 => 87
	i32 4025784931, ; 242: System.Memory => 0xeff49a63 => 103
	i32 4046471985, ; 243: Microsoft.Maui.Controls.Xaml.dll => 0xf1304331 => 51
	i32 4073602200, ; 244: System.Threading.dll => 0xf2ce3c98 => 121
	i32 4094352644, ; 245: Microsoft.Maui.Essentials.dll => 0xf40add04 => 53
	i32 4100113165, ; 246: System.Private.Uri => 0xf462c30d => 110
	i32 4102112229, ; 247: pt/Microsoft.Maui.Controls.resources.dll => 0xf48143e5 => 22
	i32 4125707920, ; 248: ms/Microsoft.Maui.Controls.resources.dll => 0xf5e94e90 => 17
	i32 4126470640, ; 249: Microsoft.Extensions.DependencyInjection => 0xf5f4f1f0 => 41
	i32 4144683026, ; 250: Refit.dll => 0xf70ad812 => 55
	i32 4150914736, ; 251: uk\Microsoft.Maui.Controls.resources => 0xf769eeb0 => 29
	i32 4181436372, ; 252: System.Runtime.Serialization.Primitives => 0xf93ba7d4 => 114
	i32 4182413190, ; 253: Xamarin.AndroidX.Lifecycle.ViewModelSavedState.dll => 0xf94a8f86 => 71
	i32 4213026141, ; 254: System.Diagnostics.DiagnosticSource.dll => 0xfb1dad5d => 97
	i32 4271975918, ; 255: Microsoft.Maui.Controls.dll => 0xfea12dee => 50
	i32 4274623895, ; 256: CommunityToolkit.Mvvm.dll => 0xfec99597 => 38
	i32 4292120959 ; 257: Xamarin.AndroidX.Lifecycle.ViewModelSavedState => 0xffd4917f => 71
], align 4

@assembly_image_cache_indices = dso_local local_unnamed_addr constant [258 x i32] [
	i32 120, ; 0
	i32 33, ; 1
	i32 54, ; 2
	i32 44, ; 3
	i32 112, ; 4
	i32 61, ; 5
	i32 80, ; 6
	i32 30, ; 7
	i32 31, ; 8
	i32 95, ; 9
	i32 43, ; 10
	i32 56, ; 11
	i32 2, ; 12
	i32 45, ; 13
	i32 30, ; 14
	i32 57, ; 15
	i32 15, ; 16
	i32 68, ; 17
	i32 14, ; 18
	i32 120, ; 19
	i32 103, ; 20
	i32 34, ; 21
	i32 26, ; 22
	i32 92, ; 23
	i32 67, ; 24
	i32 122, ; 25
	i32 114, ; 26
	i32 124, ; 27
	i32 109, ; 28
	i32 13, ; 29
	i32 7, ; 30
	i32 49, ; 31
	i32 46, ; 32
	i32 21, ; 33
	i32 35, ; 34
	i32 65, ; 35
	i32 19, ; 36
	i32 117, ; 37
	i32 88, ; 38
	i32 1, ; 39
	i32 16, ; 40
	i32 4, ; 41
	i32 113, ; 42
	i32 107, ; 43
	i32 100, ; 44
	i32 25, ; 45
	i32 48, ; 46
	i32 110, ; 47
	i32 99, ; 48
	i32 104, ; 49
	i32 93, ; 50
	i32 55, ; 51
	i32 28, ; 52
	i32 84, ; 53
	i32 68, ; 54
	i32 92, ; 55
	i32 78, ; 56
	i32 42, ; 57
	i32 3, ; 58
	i32 58, ; 59
	i32 101, ; 60
	i32 44, ; 61
	i32 70, ; 62
	i32 94, ; 63
	i32 85, ; 64
	i32 124, ; 65
	i32 16, ; 66
	i32 56, ; 67
	i32 22, ; 68
	i32 75, ; 69
	i32 20, ; 70
	i32 38, ; 71
	i32 18, ; 72
	i32 2, ; 73
	i32 66, ; 74
	i32 102, ; 75
	i32 32, ; 76
	i32 78, ; 77
	i32 62, ; 78
	i32 0, ; 79
	i32 84, ; 80
	i32 6, ; 81
	i32 89, ; 82
	i32 100, ; 83
	i32 59, ; 84
	i32 49, ; 85
	i32 89, ; 86
	i32 99, ; 87
	i32 10, ; 88
	i32 45, ; 89
	i32 5, ; 90
	i32 119, ; 91
	i32 25, ; 92
	i32 72, ; 93
	i32 82, ; 94
	i32 36, ; 95
	i32 64, ; 96
	i32 105, ; 97
	i32 119, ; 98
	i32 115, ; 99
	i32 83, ; 100
	i32 106, ; 101
	i32 116, ; 102
	i32 60, ; 103
	i32 23, ; 104
	i32 1, ; 105
	i32 98, ; 106
	i32 80, ; 107
	i32 46, ; 108
	i32 127, ; 109
	i32 17, ; 110
	i32 67, ; 111
	i32 9, ; 112
	i32 72, ; 113
	i32 85, ; 114
	i32 83, ; 115
	i32 76, ; 116
	i32 87, ; 117
	i32 47, ; 118
	i32 29, ; 119
	i32 26, ; 120
	i32 101, ; 121
	i32 8, ; 122
	i32 90, ; 123
	i32 79, ; 124
	i32 39, ; 125
	i32 5, ; 126
	i32 70, ; 127
	i32 0, ; 128
	i32 111, ; 129
	i32 69, ; 130
	i32 37, ; 131
	i32 4, ; 132
	i32 98, ; 133
	i32 115, ; 134
	i32 108, ; 135
	i32 96, ; 136
	i32 91, ; 137
	i32 52, ; 138
	i32 12, ; 139
	i32 48, ; 140
	i32 47, ; 141
	i32 109, ; 142
	i32 86, ; 143
	i32 105, ; 144
	i32 14, ; 145
	i32 40, ; 146
	i32 8, ; 147
	i32 77, ; 148
	i32 18, ; 149
	i32 125, ; 150
	i32 106, ; 151
	i32 123, ; 152
	i32 39, ; 153
	i32 13, ; 154
	i32 122, ; 155
	i32 10, ; 156
	i32 96, ; 157
	i32 126, ; 158
	i32 50, ; 159
	i32 11, ; 160
	i32 117, ; 161
	i32 20, ; 162
	i32 86, ; 163
	i32 111, ; 164
	i32 64, ; 165
	i32 15, ; 166
	i32 113, ; 167
	i32 57, ; 168
	i32 59, ; 169
	i32 21, ; 170
	i32 51, ; 171
	i32 52, ; 172
	i32 81, ; 173
	i32 27, ; 174
	i32 54, ; 175
	i32 6, ; 176
	i32 62, ; 177
	i32 19, ; 178
	i32 81, ; 179
	i32 53, ; 180
	i32 36, ; 181
	i32 125, ; 182
	i32 82, ; 183
	i32 108, ; 184
	i32 95, ; 185
	i32 66, ; 186
	i32 79, ; 187
	i32 43, ; 188
	i32 34, ; 189
	i32 73, ; 190
	i32 127, ; 191
	i32 93, ; 192
	i32 12, ; 193
	i32 74, ; 194
	i32 121, ; 195
	i32 60, ; 196
	i32 7, ; 197
	i32 107, ; 198
	i32 65, ; 199
	i32 75, ; 200
	i32 24, ; 201
	i32 118, ; 202
	i32 63, ; 203
	i32 126, ; 204
	i32 77, ; 205
	i32 3, ; 206
	i32 37, ; 207
	i32 41, ; 208
	i32 11, ; 209
	i32 94, ; 210
	i32 128, ; 211
	i32 24, ; 212
	i32 23, ; 213
	i32 118, ; 214
	i32 31, ; 215
	i32 102, ; 216
	i32 69, ; 217
	i32 28, ; 218
	i32 74, ; 219
	i32 40, ; 220
	i32 128, ; 221
	i32 33, ; 222
	i32 73, ; 223
	i32 104, ; 224
	i32 97, ; 225
	i32 61, ; 226
	i32 90, ; 227
	i32 91, ; 228
	i32 35, ; 229
	i32 116, ; 230
	i32 42, ; 231
	i32 112, ; 232
	i32 32, ; 233
	i32 88, ; 234
	i32 63, ; 235
	i32 123, ; 236
	i32 76, ; 237
	i32 58, ; 238
	i32 27, ; 239
	i32 9, ; 240
	i32 87, ; 241
	i32 103, ; 242
	i32 51, ; 243
	i32 121, ; 244
	i32 53, ; 245
	i32 110, ; 246
	i32 22, ; 247
	i32 17, ; 248
	i32 41, ; 249
	i32 55, ; 250
	i32 29, ; 251
	i32 114, ; 252
	i32 71, ; 253
	i32 97, ; 254
	i32 50, ; 255
	i32 38, ; 256
	i32 71 ; 257
], align 4

@marshal_methods_number_of_classes = dso_local local_unnamed_addr constant i32 0, align 4

@marshal_methods_class_cache = dso_local local_unnamed_addr global [0 x %struct.MarshalMethodsManagedClass] zeroinitializer, align 4

; Names of classes in which marshal methods reside
@mm_class_names = dso_local local_unnamed_addr constant [0 x ptr] zeroinitializer, align 4

@mm_method_names = dso_local local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		ptr @.MarshalMethodName.0_name; char* name
	} ; 0
], align 8

; get_function_pointer (uint32_t mono_image_index, uint32_t class_index, uint32_t method_token, void*& target_ptr)
@get_function_pointer = internal dso_local unnamed_addr global ptr null, align 4

; Functions

; Function attributes: "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind "stack-protector-buffer-size"="8" uwtable willreturn
define void @xamarin_app_init(ptr nocapture noundef readnone %env, ptr noundef %fn) local_unnamed_addr #0
{
	%fnIsNull = icmp eq ptr %fn, null
	br i1 %fnIsNull, label %1, label %2

1: ; preds = %0
	%putsResult = call noundef i32 @puts(ptr @.str.0)
	call void @abort()
	unreachable 

2: ; preds = %1, %0
	store ptr %fn, ptr @get_function_pointer, align 4, !tbaa !3
	ret void
}

; Strings
@.str.0 = private unnamed_addr constant [40 x i8] c"get_function_pointer MUST be specified\0A\00", align 1

;MarshalMethodName
@.MarshalMethodName.0_name = private unnamed_addr constant [1 x i8] c"\00", align 1

; External functions

; Function attributes: noreturn "no-trapping-math"="true" nounwind "stack-protector-buffer-size"="8"
declare void @abort() local_unnamed_addr #2

; Function attributes: nofree nounwind
declare noundef i32 @puts(ptr noundef) local_unnamed_addr #1
attributes #0 = { "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-thumb-mode,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" uwtable willreturn }
attributes #1 = { nofree nounwind }
attributes #2 = { noreturn "no-trapping-math"="true" nounwind "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-thumb-mode,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" }

; Metadata
!llvm.module.flags = !{!0, !1, !7}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!llvm.ident = !{!2}
!2 = !{!"Xamarin.Android remotes/origin/release/8.0.2xx @ 0d97e20b84d8e87c3502469ee395805907905fe3"}
!3 = !{!4, !4, i64 0}
!4 = !{!"any pointer", !5, i64 0}
!5 = !{!"omnipotent char", !6, i64 0}
!6 = !{!"Simple C++ TBAA"}
!7 = !{i32 1, !"min_enum_size", i32 4}
