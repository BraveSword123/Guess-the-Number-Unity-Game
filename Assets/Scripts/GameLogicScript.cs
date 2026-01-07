using UnityEngine;
using UnityEngine.UI; // Required when Using UI elements.
using UnityEngine.SceneManagement; // Required to restart game
using System.Collections;

public class GameLogicScript : MonoBehaviour
{
    public InputField inputNumber; // Reference to the InputField component  
    public Text output; // Reference to the Text component
    int randomNumber; // Variable to store the random number
    int counter = 0; // Variable to count number of attempts
    int prevNumber = -1; // Variable to store previous number input
    int numberChoice = 0;  // Variable to store player's number choice
    bool isOver = false; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      // Generate random number between 1 and 1000
       randomNumber = Random.Range(1, 1001);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void gameLogic(){
    // Only allow 10 attempts
      if(isOver == false){ // I want this to say if you have come to a point where the game is over 

      // Check if input is a number
        if(int.TryParse(inputNumber.text, out _) == false){
          output.text = "Please input a number!"; 
          return; 
        }

      // Convert input to integer
      numberChoice = int.Parse(inputNumber.text);

      // Check if number is the same as previous input
        if(prevNumber == numberChoice){
          output.text = "Please enter a new number!"; 
          return; 
        }

      // Check if the number is within range
        if(numberChoice < 1 || numberChoice > 1000){
          output.text = "Please enter a number in range!";
          return;  
        }

      // Only check number if game is not over
        if (output.text != "You're number is correct! You Win!"){
        // Check if number is correct, too high or too low
          if(numberChoice < randomNumber){ 
            output.text = "You're number is too low!";
          }
          else if (numberChoice > randomNumber){
            output.text = "You're number is too high!";
          }
          else if(numberChoice == randomNumber){ // We need to move this the else
            output.text = "You're number is correct! You Win!"; 
            isOver = true; 
            return; 
          }
      // Increment counter
          ++counter;
           prevNumber = numberChoice; 

           isOver = (counter >= 9)? true : false;  
          }

     }
    // If counter reaches 10, player loses
      else {
          if(numberChoice == randomNumber && output.text == "You're number is correct! You Win!"){
              return; 
          }
          else if(numberChoice == (randomNumber + 5) || numberChoice == (randomNumber - 5)){
            output.text = "You Lose! The Number was " + randomNumber + "! You were 5 numbers off!";
            return; 
          }
          else if(numberChoice == (randomNumber + 4) || numberChoice == (randomNumber - 4)){
            output.text = "You Lose! The Number was " + randomNumber + "! You were 4 numbers off!";
            return; 
          }
          else if(numberChoice == (randomNumber + 3) || numberChoice == (randomNumber - 3)){
            output.text = "You Lose! The Number was " + randomNumber + "! You were 3 numbers off!";
            return; 
          }
          else if(numberChoice == (randomNumber + 2) || numberChoice == (randomNumber - 2)){
            output.text = "You Lose! The Number was " + randomNumber + "! You were 2 numbers off!";
            return; 
          }
          else if(numberChoice == (randomNumber + 1) || numberChoice == (randomNumber - 1)){
            output.text = "You Lose! The Number was " + randomNumber + "! You were 1 number off!";
            return; 
          }
          else {
        output.text = "You Lose! The Number was " + randomNumber + "!";
          return; 
          }
      }
    }

public void restartGame() {
    // Restart Game at Current Scene 
    SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
}
}
