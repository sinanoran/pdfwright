# docs

The guide, the plans, the baselines and the decision records in this folder were written for Pdfwright and are under the same MIT licence as the code
(see [`LICENSE`](../LICENSE)).

They name and describe third-party work: fonts, the Unicode data, the WebP decoders in Go and C that the decoder was ported from, test tools and
packages. None of that material is copied into these documents. Where Pdfwright carries any of it, the licence and the permission to carry it are in
[`NOTICE`](../NOTICE), with the details for each part next to the files themselves:

- the ported WebP decoder and its test pictures: [`decisions/0001-webp-decoder.md`](decisions/0001-webp-decoder.md) and
  `tests/Pdfwright.Tests/Images/Files/webp/README.md`;
- the test fonts: `tests/Pdfwright.Tests/Fonts/README.md`;
- the Unicode data: `data/unicode/README.md` and `data/unicode/LICENSE-UNICODE.txt`.

Product and project names belong to their owners. Naming them here describes compatibility or a choice made in the project; it does not mean that
they endorse Pdfwright.
