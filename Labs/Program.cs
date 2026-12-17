if (args is ["all"])
{
    for (int i = 1; i <= 41; i++)
    {
        if (i == 16) continue; // Benchmarks need a separate Release run.
        Console.WriteLine($"--- {i:D2} ---");
        await Run(i);
    }
}
else if (args is [var arg] && int.TryParse(arg, out int id) && id is >= 1 and <= 41)
{
    await Run(id);
}
else
{
    Console.Error.WriteLine("Choose a lesson number (1-41) or all (skips benchmark 16).");
    return 1;
}
return 0;

static Task Run(int id) => id switch
{
    1 => Lab01.Run(),
    2 => Lab02.Run(),
    3 => Lab03.Run(),
    4 => Lab04.Run(),
    5 => Lab05.Run(),
    6 => Lab06.Run(),
    7 => Lab07.Run(),
    8 => Lab08.Run(),
    9 => Lab09.Run(),
    10 => Lab10.Run(),
    11 => Lab11.Run(),
    12 => Lab12.Run(),
    13 => Lab13.Run(),
    14 => Lab14.Run(),
    15 => Lab15.Run(),
    16 => Lab16.Run(),
    17 => Lab17.Run(),
    18 => Lab18.Run(),
    19 => Lab19.Run(),
    20 => Lab20.Run(),
    21 => Lab21.Run(),
    22 => Lab22.Run(),
    23 => Lab23.Run(),
    24 => Lab24.Run(),
    25 => Lab25.Run(),
    26 => Lab26.Run(),
    27 => Lab27.Run(),
    28 => Lab28.Run(),
    29 => Lab29.Run(),
    30 => Lab30.Run(),
    31 => Lab31.Run(),
    32 => Lab32.Run(),
    33 => Lab33.Run(),
    34 => Lab34.Run(),
    35 => Lab35.Run(),
    36 => Lab36.Run(),
    37 => Lab37.Run(),
    38 => Lab38.Run(),
    39 => Lab39.Run(),
    40 => Lab40.Run(),
    41 => Lab41.Run(),
    _ => throw new ArgumentOutOfRangeException(nameof(id))
};
