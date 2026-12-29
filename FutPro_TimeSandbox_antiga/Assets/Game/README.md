# Assets/Game

Estrutura ativa do cliente Unity para o APK.

- `Art/Characters`: imagens originais guardadas para uso nos personagens.
- `Art/Stadium`, `Art/Cards`, `Art/Icons`, `Art/Backgrounds`, `Art/Materials`: artes e materiais do jogo.
- `Animations/Players`: FBX de animação importados no projeto.
- `Animations/Menu` e `Animations/Transitions`: destinos para animações novas.
- `Prefabs/UI`, `Prefabs/Players`, `Prefabs/Cards`, `Prefabs/Panels`: destinos para prefabs.
- `Scenes/Main.unity`: cena principal do APK.
- `Scripts/Core`, `Scripts/UI`, `Scripts/Data`: scripts Unity organizados por função.
- `Settings`: destino para configurações específicas do jogo.

As cartas ainda carregadas por `Resources.Load` permanecem em `Assets/Resources/cartas`, e os assets de interface carregados pelo runtime continuam em `Assets/Resources/Menu`. Os caminhos da cena e das ferramentas de configuração foram atualizados para esta árvore.
