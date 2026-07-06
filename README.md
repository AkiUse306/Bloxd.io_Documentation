# Bloxd.io Documentation

Welcome to the Bloxd.io Documentation repository. This project contains a complete documentation site scaffold for Bloxd.io, including a large MkDocs-powered documentation collection and a parallel ASP.NET Core website prototype.

## What’s included

- **MkDocs documentation site** built from `mkdocs.yml` and the `docs/` folder
- **Static documentation export** generated at `site/`
- **ASP.NET Core Razor Pages app** in `website/` for the `.NET` website prototype
- **GitHub Actions workflows** for deploying both the MkDocs site and a static export of the `.NET` website

## Features

- Structured documentation with over 500 pages
- Wiki-style organization by section
- Local preview support for MkDocs
- GitHub Pages deployment for the built docs
- Static export workflow for the ASP.NET Core site

## Preview locally

To preview the documentation locally using MkDocs:

```bash
cd /workspaces/Bloxd.io_Documentation
pip install -r requirements.txt
mkdocs serve
```

Then open:

```text
http://127.0.0.1:8000/
```

## GitHub Pages deployment

This repository supports two deployment workflows:

1. **MkDocs site deployment**
   - Workflow: `.github/workflows/pages.yml`
   - Build output: `site/`
   - Publish branch: `gh-pages`

2. **Static export of the ASP.NET Core app**
   - Workflow: `.github/workflows/website-export.yml`
   - Export output: `website-export/127.0.0.1:5000`
   - Publish branch: `gh-pages-website`

## Notes

- The `gh-pages` branch serves the built MkDocs documentation.
- The `gh-pages-website` branch contains a static export snapshot of the `website/` ASP.NET Core app.
- GitHub Pages cannot run the live `.NET` app directly; it can only host static HTML assets.

## Project structure

- `docs/` — MkDocs source content
- `mkdocs.yml` — MkDocs configuration
- `site/` — generated static site output
- `website/` — ASP.NET Core Razor Pages prototype
- `.github/workflows/` — GitHub Actions deployment flows

## Contact

If you want to adjust the deployment strategy, I can help:

- switch GitHub Pages to serve the `.NET` static export only
- merge deployment into a single branch
- add a custom landing page or documentation navigation support

# Game
This project was based on a game called bloxed.io. Check out their games at https://bloxd.io/
