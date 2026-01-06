// See https://aka.ms/new-console-template for more information

// Console.WriteLine("Hello, World!");
//
// // decimal
// decimal price = 19.95m;
// Console.WriteLine($"Price: {price}");
//
// // float
// float temperature = 36.6f;
// Console.WriteLine($"Temperature: {temperature}");
//
// // long
// long population = 7800000000;
// Console.WriteLine($"Population: {population}");
//
// // short
// short age = 25;
// Console.WriteLine($"Age: {age}");
//
// // char
// char grade = 'A';
// Console.WriteLine($"Grade: {grade}");
//
// // bool
// bool isFinished = true;
// Console.WriteLine($"Is Finished? {isFinished}");


// #region Session 2
//
// //Value
// int costPerKilo = 100;
// int totalPrice = 0;
//
// Console.WriteLine("welcome to the Golden Cargo Ship");
//
// //user input
// Console.WriteLine("please enter your cargo weight");
// int cargoWeight = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Your cargo weight is : {cargoWeight} kg.");
//
//
// //progress logic 
// if (cargoWeight <= 20)
// {
//     totalPrice = cargoWeight * costPerKilo;
// }
// else if (cargoWeight is > 20 and <= 40)
// {
//     costPerKilo += 5; //costPerkilo = costPerKilo + 5;
// }
// else
//
//
//     Console.WriteLine($"Your total cost is : {totalPrice} kg.");
//
//
// //output
// Console.WriteLine("Your bill is ready...");
// Console.WriteLine($"total cost is : {totalPrice} kg.");
//
// #endregion


// #region Session3
//
// // string[] names = { "Shamsi", "Mahvash", "goli" };
// // foreach (string name in names)
// // {
// //     Console.WriteLine(name);
// // }
//
// string[] amghezi= new string[5];
// for (int x = 0; x < amghezi.Length; x++)
// {
//    Console.WriteLine("please enter your name:"); 
//    amghezi[x] = Console.ReadLine();
// }
//
// for (int i = 1; i <= 10; i++) {
//    Console.WriteLine(i); 
// }
//
// Console.WriteLine("Ready or not, here I come!");
//
//
// #endregion

// #region Session4
//
//
// float maxHealth = 100;
// float currentHealth = 0;
// float shield = 50;
// currentHealth = maxHealth;
//
// bool isAlive=true;
//
// float damage = Convert.ToSingle(Console.ReadLine());
//
// while (isAlive)
// {
//   
// }
//
// // float shieldDamage ()
//
// float TakeDamage(float amount)
// {
//     currentHealth -= amount;
//     if(currentHealth <= 0)
//     {
//         Die();
//     }
//     return currentHealth;
// }
//
// void Die()
// {
//     currentHealth = 0;
//     Console.WriteLine("player is dead");
// }
//
//     
//     
// Console.WriteLine($"You have {TakeDamage(damage)} health left");
//
// #endregion


#region RockPaperScissors

Console.WriteLine("Welcome to RockPaperScissors!, please select an option (Rock, Paper, Scissors)");

string userInput = Console.ReadLine();

string[] options = {"Rock", "Paper", "Scissors"};

int computerChoice = new Random().Next(0, 3);

string computerSelected = options[computerChoice];

Console.WriteLine($"You selected  {userInput}. The computer selected {computerSelected}.");

if (userInput == computerSelected)
{
    Console.WriteLine("its a tie!");
}
else if (userInput == "Rock" && computerSelected == "Scissors")
{
    Console.WriteLine("You won!");
}
else if (userInput == "Paper" && computerSelected == "Rock")
{
    Console.WriteLine("You won!");
}
else if (userInput == "Scissors" && computerSelected == "Paper")
{
    Console.WriteLine("You won!");
}
else
{
    Console.WriteLine("You Lose!!!");
}
#endregion

#region RockPaperScissors (2)

Random random = new Random();
bool playAgain = true;
string player;
string computer;
string answer;

while (playAgain)
{
    player = "";
    computer = "";
    answer = "";
    while (player != "rock" && player != "paper" && player != "scissors" )
    {
        Console.WriteLine("Enter  rock, paper, scissors: ");
        player = Console.ReadLine();
    }
    
    int randomNum = random.Next(1, 4);
    switch (randomNum)
    {
        case 1:
            computer = "rock";
            break;
        case 2:
            computer = "paper";
            break;
        case 3:
            computer = "scissors";
            break;
    }
  Console.WriteLine("player:" +  player );
  Console.WriteLine("computer:" +  computer);

  switch (player)
  {
      case "rock":
          if (computer == "rock")
          {
              Console.WriteLine("its a draw!");
          }
          else if (computer == "paper")
          {
              Console.WriteLine("You lose!");
          }
          else
          {
              Console.WriteLine("You win!");
          }
          break;
      case "paper":
          if (computer == "rock")
          {
              Console.WriteLine("You win!");
          }
          else if (computer == "paper")
          {
              Console.WriteLine("its a draw!");
          }
          else
          {
              Console.WriteLine("You lose!");
          }
          break;
      case "scissors":
          if (computer == "rock")
          {
              Console.WriteLine("You lose!");
          }
          else if (computer == "paper")
          {
              Console.WriteLine("You win!");
          }
          else
          {
              Console.WriteLine("its a draw!");
          }  
          break;
  }
  Console.WriteLine("Would you like to play again? (y/n)");
  answer = Console.ReadLine();
  
  if (answer == "y")
  {
    playAgain = true;
  }
  else
  {
      playAgain = false;
  }
}

#endregion