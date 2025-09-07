// LunarLanderControl - uge 1 opgave

//Funktion der bestemmer thruster ud fra højden

int Control(int altitude)
{
    if (altitude > 100) 
        return 0; //Begrundelse: For højt oppe, sluk thruster,spare brændstof

    if (altitude > 0) 
        return 1; // Begrundelse: Mellem 1 og 100, i landingszonen, tænd thruster for at bremse

    return 0; //Begrundelse: På eller under jorden :D, sluk thruster
}

//Tester  om Control giver det rigtige
void Test(int altitude)
{
    var thruster = Control(altitude);
    var korrekt =
        (altitude > 100 && thruster == 0) ||
        (altitude <= 100 && altitude > 0 && thruster == 1) ||
        (altitude <= 0 && thruster == 0);

    var resultat = korrekt ? "[OK]" : "[FEJL]";
    Console.WriteLine($"altitude={altitude}, thruster={thruster} {resultat}");
}

// Kalder tests
Test(150);
Test(100);
Test(50);
Test(0);
Test(-1);