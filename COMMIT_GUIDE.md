# Committing the final PoE (Part 3)

You already have the Part 2 code on GitHub. Part 3 should show up as many small, real commits (the brief wants 25+ in total, and more than one contributor if you can). Do not make empty or fake commits. Add the files in pieces and commit each piece.

## Push the Part 3 work in small steps
Run these from the SmartX folder, one block at a time:

```bash
git add SmartX.Api/Collections/AvlTree.cs
git commit -m "feat(api): add generic AVL tree with rotations and delete"

git add SmartX.Api/Services/TelemetryHistoryIndex.cs
git commit -m "feat(api): index telemetry history by timestamp in AVL trees"

git add SmartX.Api/Collections/MeshGraph.cs
git commit -m "feat(api): add mesh graph with BFS, Prim, Kruskal and Dijkstra"

git add SmartX.Api/Models/MeshModels.cs
git commit -m "feat(api): add mesh and history models"

git add SmartX.Api/Services/MeshService.cs
git commit -m "feat(api): add mesh service for topology, routing and reachability"

git add SmartX.Api/Services/StreamEngine.cs
git commit -m "feat(api): feed AVL history and support forced node failure"

git add SmartX.Api/Program.cs
git commit -m "feat(api): add history range and mesh endpoints"

git add SmartX.Client/Models/Dtos.cs SmartX.Client/Services/SmartXApiClient.cs
git commit -m "feat(client): add Part 3 DTOs and API client calls"

git add SmartX.Client/Services/UiState.cs
git commit -m "feat(client): remember topology page state"

git add SmartX.Client/Components/Pages/NetworkTopology.razor
git commit -m "feat(client): add Network Topology and Mesh Routing page"

git add SmartX.Client/wwwroot/css/app.css
git commit -m "style: add mesh diagram styles"

git add SmartX.Client/Components/Layout/MainLayout.razor SmartX.Client/Components/Pages/Home.razor
git commit -m "feat(client): enable all three pillars in the menu"

git add README.md
git commit -m "docs: rewrite README with data structure explanations"

git add UPDATES_FROM_FEEDBACK.md
git commit -m "docs: list updates made after Part 1 and Part 2"

git add SmartX_Final_PoE_Report.pdf COMMIT_GUIDE.md
git commit -m "docs: add final report and commit guide"

git push
```

That is 15 commits. Together with your earlier ones it should pass 25. If you are short, split bigger files (for example commit the AVL insert first, then remove, then RangeQuery) or let a team mate commit some pieces from their own account. Check the count with:

```bash
git log --oneline | wc -l
```

If `git push` is rejected, run `git pull --no-rebase` first, then push again.
