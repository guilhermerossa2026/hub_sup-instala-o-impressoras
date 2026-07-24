# Manual de Configuração do Repositório de Drivers (GitHub)

Para que a **Central de Instalação de Impressoras** da Inovar Sistemas funcione perfeitamente com a biblioteca de download remoto, siga estas instruções simples para criar o seu repositório de drivers e colocar os arquivos lá.

---

## Passo 1: Criar o Repositório no GitHub (Gratuito)

1. Crie uma conta ou faça login no [GitHub](https://github.com).
2. Clique no botão **"New"** (ou acesse `https://github.com/new`) para criar um novo repositório.
3. Configure com as seguintes informações:
   - **Repository name:** `printer-drivers` (ou outro nome de sua escolha).
   - **Public/Private:** Marque como **Public** (Público), para que o aplicativo consiga ler o arquivo JSON e baixar os drivers sem precisar de senhas ou tokens de autenticação.
   - **Add a README file:** Marque esta opção para inicializar o repositório com facilidade.
4. Clique em **"Create repository"**.

---

## Passo 2: Adicionar o Manifesto `drivers.json`

O arquivo `drivers.json` indica ao aplicativo quais marcas, modelos, versões de drivers e comandos ESC/POS estão disponíveis.
1. No seu repositório do GitHub, clique em **"Add file" ➔ "Create new file"**.
2. No nome do arquivo, digite `drivers.json`.
3. Abra o arquivo [drivers.json](file:///C:/Users/Alisson%20Inovar/.gemini/antigravity/scratch/printer-installer-hub/drivers.json) criado na pasta do projeto, copie todo o seu conteúdo JSON e cole na caixa de texto do GitHub.
4. Clique em **"Commit changes..."** para salvar o arquivo no GitHub.

---

## Passo 3: Baixar e Enviar os Drivers (.zip)

Para cada impressora que deseja disponibilizar para download no Hub, você deve compactar a pasta contendo os drivers (arquivos `.inf`, `.cat`, `.sys`, `.dll`) em um arquivo formato `.zip` com o nome exato configurado no `drivers.json`.

Por exemplo, para o modelo **Elgin i9**:
1. Baixe o driver original do site da Elgin.
2. Extraia o conteúdo e certifique-se de localizar o arquivo `.inf` principal (ex: `elgin_i9.inf`).
3. Compacte a pasta do driver no formato ZIP e nomeie o arquivo como: **`elgin_i9.zip`** (Exatamente como mapeado no JSON).
4. No GitHub, clique em **"Add file" ➔ "Upload files"**.
5. Arraste e solte o arquivo `elgin_i9.zip` para a caixa de upload.
6. Clique em **"Commit changes"**.

Repita o mesmo processo de upload com as outras impressoras (ex: `elgin_i8.zip`, `epson_t20iii.zip`, `bematech_4200.zip`).

---

## Passo 4: Atualizar a URL no Aplicativo (Opcional)

Por padrão, o aplicativo está configurado para buscar os arquivos da organização de teste da Inovar Sistemas. 
Se você criou o repositório sob o usuário `suporte-inovar` com o repositório `printer-drivers`, o endereço base de download será:
`https://raw.githubusercontent.com/suporte-inovar/printer-drivers/main/`

Caso precise alterar este endereço base no aplicativo, basta abrir o arquivo [Program.cs](file:///C:/Users/Alisson%20Inovar/.gemini/antigravity/scratch/printer-installer-hub/Program.cs), localizar a variável `BaseRepoUrl` no topo da classe `MainWindow` e substituir pelo seu novo endereço URL. Após fazer isso, execute o arquivo `compile.bat` para gerar a versão atualizada do aplicativo.
