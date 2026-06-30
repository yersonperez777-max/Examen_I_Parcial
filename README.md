# PM2Examen — Site Visitor App (proyecto completo, listo para abrir)

## Como abrirlo
1. Descomprime el ZIP.
2. Abre el archivo **PM2Examen.sln** con Visual Studio 2022 (con la carga de trabajo ".NET Multi-platform App UI development" instalada).
3. Visual Studio va a restaurar los paquetes NuGet automaticamente (sqlite-net-pcl y Microsoft.Maui.Controls.Maps, ya estan referenciados en el .csproj).
4. Arriba selecciona el dispositivo Android (emulador o tu celular conectado por USB con depuracion activada).
5. Dale en Run.

## Unico paso manual obligatorio: API Key de Google Maps
Sin esto el mapa sale en gris/blanco. Es gratis:
1. Ve a https://console.cloud.google.com/
2. Crea un proyecto > habilita "Maps SDK for Android" > Credenciales > Crear API Key.
3. Abre Platforms/Android/AndroidManifest.xml en este proyecto y reemplaza:
   <meta-data android:name="com.google.android.geo.API_KEY" android:value="PON_AQUI_TU_API_KEY" />
   con tu key real.

## Antes de entregar, segun tu examen:
1. Renombra el proyecto/namespace PM2Examen por el formato pedido: PM2[E o Examen][Cuenta]. En Visual Studio: clic derecho en el proyecto > Rename, y "Buscar y reemplazar" (Ctrl+Shift+H) todas las apariciones de PM2Examen por tu nombre real (ej PM2E2138), incluyendo en el .csproj, .sln y namespaces de los .cs.
2. Sube el proyecto a GitHub (no se permite Google Drive).
3. Llena tus datos en el documento de portada del examen.

## Estructura
PM2Examen.sln
PM2Examen.csproj
MauiProgram.cs        -> arranque de la app, registra mapas
App.xaml / App.xaml.cs -> define que la app inicia en PantallaInicial
Platforms/Android/    -> MainActivity, MainApplication, permisos (manifest)
Resources/             -> iconos y splash (basicos, puedes cambiarlos)
Models/Sitio.cs        -> clase del sitio (Id, Descripcion, Latitud, Longitud, ImagenBase64)
Services/DatabaseService.cs -> guardar / listar / eliminar en SQLite
Views/
  PantallaInicial.xaml(.cs) -> pantalla 1: foto, GPS automatico, descripcion, guardar
  PantallaLista.xaml(.cs)   -> pantalla 2: lista, eliminar, ir al mapa
  PantallaMapa.xaml(.cs)    -> pantalla 3: pin en el mapa, GPS, compartir imagen

## Notas
- Probar GPS/camara/mapa funciona mejor en un dispositivo Android real o emulador con Google Play Services, no en Windows.
