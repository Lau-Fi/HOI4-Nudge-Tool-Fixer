// For more information see https://aka.ms/fsharp-console-apps
open System
Console.OutputEncoding <- Text.Encoding.UTF8
open System.IO
printfn "

☢ |||||| Welcome to the HOI4 nudge tool fixer, written in F#. |||||| ☯
Made by Skytunnel.

"
printfn "Please point to the BASE Hearts of Iron IV directory (Normally under ./documents/Paradox Interactive)"
printfn ""

let rec basePath () =
    printf "Path: "
    match Console.ReadLine() with
    | null | "" ->
        printfn "You didn't enter any path!"
        basePath()
    | s -> s

let modPath = Path.Combine(basePath(), "mod")
printfn $"Your current path is: {modPath}"

printfn "Choose your mod you want to fix"

let modFolders =
    if Directory.Exists(modPath) then
        Directory.GetDirectories(modPath)
    else
        [||]
modFolders
    |> Array.map Path.GetFileName
    |> Array.indexed
    |> Array.iter (fun (i, folder) -> printfn $"{i+1}> {folder}")

let rec modFolderChoice () =
    printfn "Choose your mod to work on (number): "
    match Int32.TryParse(Console.ReadLine()) with
    | (true, value) -> value
    | (false, _) ->
        printfn "That's not a valid number!"
        modFolderChoice()
let chosenMod = modFolders[modFolderChoice()-1]

printfn $"You are currently in: {chosenMod}"

let rec chosenAction () =
    printfn "

    What do you want to do:

    1. After creating state, fix localisation, folders, and fix new state file.
    2. Validate all touched state buildings (WIP).

    Choice: 
    "
    match Int32.TryParse(Console.ReadLine()) with
    | (true, value) -> value
    | (false, _) ->
        printfn "That's not a valid number!"
        chosenAction()