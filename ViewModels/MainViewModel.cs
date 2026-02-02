using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;

namespace LR4_AvaloniaProject.ViewModels;

public partial class MainViewModel : ObservableObject
{
  [ObservableProperty]
  private string _inputSentence = string.Empty;

  [ObservableProperty]
  private string _filterChar = string.Empty;

  [ObservableProperty]
  private string _resultMessage = "Your result will appear here.";

  [RelayCommand]
  private void ProcessSentence()
  {
    // Validation: Ensure input isn't empty
    if (string.IsNullOrWhiteSpace(InputSentence))
    {
      ResultMessage = "Please enter a valid sentence.";
      return;
    }

    // Validation: Ensure a character is specified
    if (string.IsNullOrEmpty(FilterChar))
    {
      ResultMessage = InputSentence;
      return;
    }

    char target = FilterChar[0];

    // Core Logic: 
    // 1. Split by space
    // 2. Filter out words containing the target character
    // 3. Rejoin with spaces
    string[] words = InputSentence.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    var filteredWords = words.Where(word =>
        !word.Contains(target, StringComparison.CurrentCultureIgnoreCase));

    ResultMessage = string.Join(" ", filteredWords);
  }

  [RelayCommand]
  private void Clear()
  {
    InputSentence = string.Empty;
    FilterChar = string.Empty;
    ResultMessage = "Your result will appear here.";
  }
}