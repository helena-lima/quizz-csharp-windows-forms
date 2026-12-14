# Quizz — C# Windows Forms

Jogo de perguntas e respostas desenvolvido por **Helena Lima** no âmbito da UC00607 do curso de Técnico Especialista em Programação e Sistemas de Informação do CINEL.

## Sobre o projeto

O Quizz desafia o jogador em três temas — **Desporto, História e Cinema** — ou num modo misto com perguntas dos três temas. O jogo tem 90 perguntas guardadas em XML, distribuídas por 3 níveis. Em cada nível são apresentadas 5 perguntas e é necessário acertar pelo menos 4 para avançar.

## Funcionalidades

- Menu principal e configuração do nome do jogador e do tema
- 90 perguntas em XML: 30 de Desporto, 30 de História e 30 de Cinema
- Modo Mix com perguntas de todos os temas
- Sorteio de perguntas sem repetição dentro do nível
- 3 níveis de progressão, com mínimo de 4 respostas certas para avançar
- Temporizador durante o jogo
- Pontuações mais altas guardadas em XML e apresentadas ordenadas
- Efeitos sonoros e identidade visual própria

## Tecnologias

- C#
- Windows Forms
- .NET Framework 4.7.2
- XML para perguntas e highscores
- Visual Studio

## Estrutura

- `FrmMenu` — menu principal
- `FrmConfiguracao` — nome do jogador e escolha do tema
- `FrmJogo` — lógica principal do jogo, leitura das perguntas, sorteio, respostas, níveis e temporizador
- `FrmHighscores` — leitura e ordenação das melhores pontuações
- `Perguntas.xml` — base de perguntas
- `Highscores.xml` — registo das pontuações

## Como executar

1. Descarregar o projeto completo: no GitHub, Code → Download ZIP (ou clonar o repositório).
2. Na pasta extraída, abrir Quizz.sln no Visual Studio 
3. Confirmar que o .NET Framework 4.7.2 está instalado.
4. Compilar e executar o projeto `Quizz`.

Os ficheiros `Perguntas.xml` e `Highscores.xml` são copiados para a pasta de saída durante a compilação.

## Autora

**Helena Lima** — estudante de Programação e Sistemas de Informação no CINEL e de Engenharia de Software na Unigran, em transição de carreira para a área de tecnologia.
