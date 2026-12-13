# INDUSTRIAL ADVENTURE 2D

```text
+--------------------------------------------------------------+
|                                                              |
|   ___ _   _ ____  _   _ ____ _____ ____  ___    _    _       |
|  |_ _| \ | |  _ \| | | / ___|_   _|  _ \|_ _|  / \  | |      |
|   | ||  \| | | | | | | \___ \ | | | |_) || |  / _ \ | |      |
|   | || |\  | |_| | |_| |___) || | |  _ < | | / ___ \| |___   |
|  |___|_| \_|____/ \___/|____/ |_| |_| \_\___/_/   \_\_____|  |
|                                                              |
|                     ADVENTURE 2D                             |
|                                                              |
|             EXPLORE  >  COLLECT  >  SURVIVE                  |
|                                                              |
+--------------------------------------------------------------+
```

**Jogo de plataforma 2D com tematica de automacao industrial.**

Projeto academico desenvolvido para a disciplina de **Game Development da UniFECAF**, utilizando **Unity 6.3 LTS** e **C#**.

## Historia

Uma falha atinge uma fabrica automatizada. O personagem precisa atravessar setores industriais, recuperar componentes, reativar paineis de controle e enfrentar um robo que saiu de controle.

## Fases

```text
[ MENU INICIAL ]
       |
       v
[ FASE 1 - ENTRADA INDUSTRIAL ]
  Plataformas + 3 componentes + painel
       |
       v
[ FASE 2 - AREA INDUSTRIAL ]
  Novo percurso + coleta + painel
       |
       v
[ FASE 3 - ROBO FORA DE CONTROLE ]
  Perseguicao + defesa + ataque
       |
       v
[ MISSAO CONCLUIDA ]
```

## Controles

| Tecla | Acao |
|:--|:--|
| `A` / `D` ou setas | Movimentar |
| `Espaco` | Pular |
| `Shift` + movimento | Correr |
| `J` | Atacar |
| `K` (segurar) | Defender |

## Recursos implementados

- Fisica 2D com `Rigidbody2D` e colisores.
- Caminhada, corrida e salto com deteccao de solo.
- Animacoes de personagem com `Animator` e sprites.
- Coleta de componentes e pontuacao acumulada.
- HUD com pontuacao e barras de vida.
- Transicao de cenas mediante objetivos.
- Robo inimigo que persegue o jogador.
- Arma mecanica animada por codigo (Coroutine).
- Ataque, defesa, dano e estados de vitoria/derrota.
- Musica nas fases e efeitos sonoros.
- Build executavel para Windows, testado pelo autor.

## Estrutura do projeto

```text
IndustrialAdventure2D/
|-- Assets/
|   |-- Animations/
|   |-- Audio/
|   |-- Scenes/
|   |-- Scripts/
|   |-- Settings/
|   |-- Sprites/
|   `-- TextMesh Pro/
|-- Packages/
|-- ProjectSettings/
|-- .gitignore
`-- README.md
```

## Como abrir na Unity

1. Instale o Unity Hub e uma versao compativel da Unity 6.3 LTS.
2. Clone este repositorio:

   ```bash
   git clone https://github.com/marcosamambaia/IndustrialAdventure2D.git
   ```

3. No Unity Hub, selecione **Add project from disk** e escolha a pasta clonada.
4. Aguarde a importacao dos pacotes.
5. Abra `Assets/Scenes/Fase00_MenuIniciar.unity`.
6. Pressione **Play**.

> **Nota sobre audio:** musicas comerciais usadas na versao local de desenvolvimento nao estao neste repositorio. Portanto, certas trilhas podem estar ausentes ao abrir o projeto clonado. Nao distribua gravacoes de terceiros sem permissao.

## Tecnologias

`Unity 6.3 LTS`  |  `C#`  |  `Visual Studio`  |  `TextMeshPro`  |  `Git`

## Creditos e licencas

- **Desenvolvimento e programacao:** Marco Pedro (`marcosamambaia`).
- **Efeitos de audio proprios:** `Entrada1.mp3` e `GRITO.mp3`, conforme informado pelo autor.
- **Arte e outros recursos:** completar com autores, fontes e licencas dos assets utilizados antes de disponibilizar o projeto publicamente.

## Status

```text
[OK] Menu inicial
[OK] Tres fases
[OK] Movimentacao e combate
[OK] HUD, audio e animacoes
[OK] Build Windows testado
[  ] Creditos completos dos assets externos
[  ] Verificacao do projeto em outro computador
```

---

**Industrial Adventure 2D** | Projeto academico - UniFECAF

 Observações
O projeto foi desenvolvido para fins educacionais.

Os recursos visuais e sonoros de terceiros devem respeitar suas respectivas licenças de utilização.
