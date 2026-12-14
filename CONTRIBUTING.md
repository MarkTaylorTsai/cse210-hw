# Contributing

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Create a branch, make your change, and add or update tests in `tests/Cse210.Tests`.
3. Before opening a pull request, run:

   ```bash
   dotnet format cse210-ww-student-template.sln
   dotnet build cse210-ww-student-template.sln
   dotnet test cse210-ww-student-template.sln
   ```

Keep each assignment in its own `weekNN/<Name>` project, with its own namespace
(`Cse210.WeekNN.<Name>`), so the test project can reference all of them.
