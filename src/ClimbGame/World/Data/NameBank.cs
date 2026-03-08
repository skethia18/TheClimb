namespace ClimbGame.World;

/// <summary>
/// Static name pools used by all procedural generators (coaches, players, ADs).
/// Grouped by plausible coaching/football demographics.
/// </summary>
public static class NameBank
{
    public static readonly string[] FirstNames =
    [
        // Common American male names weighted toward coaching demographics
        "James", "John", "Robert", "Michael", "David", "William", "Richard",
        "Joseph", "Thomas", "Charles", "Christopher", "Daniel", "Matthew",
        "Anthony", "Mark", "Donald", "Steven", "Paul", "Andrew", "Joshua",
        "Kenneth", "Kevin", "Brian", "George", "Timothy", "Ronald", "Edward",
        "Jason", "Jeffrey", "Ryan", "Jacob", "Gary", "Nicholas", "Eric",
        "Jonathan", "Stephen", "Larry", "Justin", "Scott", "Brandon",
        "Benjamin", "Samuel", "Raymond", "Gregory", "Frank", "Alexander",
        "Patrick", "Jack", "Dennis", "Jerry", "Tyler", "Aaron", "Jose",
        "Adam", "Nathan", "Henry", "Zachary", "Douglas", "Peter", "Kyle",
        "Walter", "Ethan", "Jeremy", "Harold", "Terry", "Sean", "Austin",
        "Gerald", "Carl", "Keith", "Roger", "Arthur", "Lawrence", "Dylan",
        "Joe", "Alan", "Juan", "Albert", "Willie", "Wayne", "Roy",
        "Ralph", "Randy", "Eugene", "Vincent", "Russell", "Bobby", "Louis",
        "Philip", "Johnny", "Billy", "Chris", "Tony", "Mike", "Dave",
        "Marcus", "Darius", "Jamal", "DeShawn", "Andre", "Malik", "Devon",
        "Tyrone", "Antoine", "Darnell", "Kendrick", "Lamar", "Tavon",
        "Broderick", "Cortez", "Rashad", "Terrell", "Damien", "Quinton",
        "Reggie", "LeVar", "Dontae", "Marlon", "Cedric", "Alvin",
    ];

    public static readonly string[] LastNames =
    [
        // Diverse American last names common in coaching ranks
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller",
        "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez",
        "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin",
        "Lee", "Perez", "Thompson", "White", "Harris", "Sanchez", "Clark",
        "Ramirez", "Lewis", "Robinson", "Walker", "Young", "Allen", "King",
        "Wright", "Scott", "Torres", "Nguyen", "Hill", "Flores", "Green",
        "Adams", "Nelson", "Baker", "Hall", "Rivera", "Campbell", "Mitchell",
        "Carter", "Roberts", "Turner", "Phillips", "Evans", "Parker", "Edwards",
        "Collins", "Stewart", "Morris", "Morgan", "Reed", "Cook", "Bell",
        "Murphy", "Bailey", "Cooper", "Richardson", "Cox", "Howard", "Ward",
        "Brooks", "Watson", "Kelly", "Sanders", "Price", "Bennett", "Wood",
        "Barnes", "Ross", "Henderson", "Coleman", "Jenkins", "Perry", "Powell",
        "Long", "Patterson", "Hughes", "Flores", "Washington", "Butler",
        "Simmons", "Foster", "Gonzales", "Bryant", "Alexander", "Russell",
        "Griffin", "Diaz", "Hayes", "Myers", "Ford", "Hamilton", "Graham",
        "Sullivan", "Wallace", "Woods", "Cole", "West", "Jordan", "Owens",
        "Reynolds", "Fisher", "Ellis", "Harrison", "Gibson", "Mcdonald",
        "Cruz", "Marshall", "Ortiz", "Gomez", "Murray", "Freeman",
        "Stone", "Hawkins", "Cross", "Garrett", "Shaw", "Burns",
    ];

    // Coaching archetypes / specialties by side of ball
    public static readonly string[] OffensiveSpecialties =
    [
        "Run Game", "Pass Game", "RPO", "Air Raid", "West Coast", "Spread",
        "Option", "Play Action", "Red Zone", "Short Yardage", "Two-Minute Drill",
        "Quarterback Development", "Receiver Corps", "Offensive Line",
        "Screen Game", "Motion Offense", "Tempo Offense",
    ];

    public static readonly string[] DefensiveSpecialties =
    [
        "Pass Rush", "Cover 2", "Zone Blitz", "4-3 Front", "3-4 Front",
        "Nickel Package", "Cover 3", "Man Coverage", "Run Defense",
        "Linebacker Development", "Secondary", "Defensive Line",
        "Pressure Packages", "Goal Line Defense", "Two-Minute Defense",
        "Third Down Defense", "Red Zone Defense",
    ];

    public static readonly string[] SpecialTeamsSpecialties =
    [
        "Kickoff Coverage", "Punt Return", "Field Goal Block",
        "Kicker Development", "Gunner Development", "Return Game",
    ];

    public static readonly string[] ScoutingSpecialties =
    [
        "Southeast", "Southwest", "Midwest", "Northeast", "West Coast",
        "Texas", "Florida", "Georgia Pipeline", "National", "Junior College",
        "International", "Transfer Portal", "Sleeper Detection",
    ];

    public static string RandomFirst(Random rng) =>
        FirstNames[rng.Next(FirstNames.Length)];

    public static string RandomLast(Random rng) =>
        LastNames[rng.Next(LastNames.Length)];

    public static string RandomName(Random rng) =>
        $"{RandomFirst(rng)} {RandomLast(rng)}";
}
