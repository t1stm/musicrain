import { describe, expect, it } from 'vitest';
import { activeIndexAt, readWords, sungShare } from './lyrics';
import type { LyricLine } from '$requests/lyrics';

const song: LyricLine[] = [
	{ at: 0, text: '' },
	{ at: 12.34, text: 'Alle warten auf das Licht' },
	{ at: 20, text: 'fürchtet euch fürchtet euch nicht' },
	{ at: 30.5, text: 'die Sonne scheint mir aus den Augen' }
];

describe('activeIndexAt', () => {
	it('is -1 before the first line, which is the intro and not line zero', () => {
		expect(activeIndexAt([{ at: 5, text: 'late start' }], 0)).toBe(-1);
		expect(activeIndexAt([{ at: 5, text: 'late start' }], 4.999)).toBe(-1);
	});

	// The boundary that matters: off by one here means every line flips a frame early
	// for the whole song.
	it('takes the line exactly on its own timestamp', () => {
		expect(activeIndexAt(song, 12.34)).toBe(1);
		expect(activeIndexAt(song, 20)).toBe(2);
	});

	it('holds the previous line between two timestamps', () => {
		expect(activeIndexAt(song, 19.999)).toBe(1);
		expect(activeIndexAt(song, 12.35)).toBe(1);
	});

	it('holds the last line after it, for as long as the song runs', () => {
		expect(activeIndexAt(song, 30.5)).toBe(3);
		expect(activeIndexAt(song, 600)).toBe(3);
	});

	it('answers -1 for an empty song rather than throwing', () => {
		expect(activeIndexAt([], 10)).toBe(-1);
		expect(activeIndexAt([], 0)).toBe(-1);
	});

	it('handles a single-line file at both ends', () => {
		const one: LyricLine[] = [{ at: 10, text: 'only' }];
		expect(activeIndexAt(one, 9.9)).toBe(-1);
		expect(activeIndexAt(one, 10)).toBe(0);
		expect(activeIndexAt(one, 11)).toBe(0);
	});
});

describe('readWords', () => {
	it('leaves a line without word stamps alone, whatever else is in angle brackets', () => {
		const line: LyricLine = { at: 1, text: 'I <3 you <b>' };
		expect(readWords(line)).toBe(line);
	});

	// the shape LRCLIB serves: a stamp that ends a word, then one that starts the next
	it('reads the words with the breath between them', () => {
		expect(readWords({ at: 59.55, text: '<00:59.55>Even <01:00.32><01:00.44>flow, <01:01.86><01:02.5>on<01:03.678>' })).toEqual({
			at: 59.55,
			text: 'Even flow, on',
			words: [
				{ at: 59.55, until: 60.32, text: 'Even ' },
				{ at: 60.44, until: 61.86, text: 'flow, ' },
				{ at: 62.5, until: 63.678, text: 'on' }
			]
		});
	});

	it('takes one stamp as the end of a word and the start of the next', () => {
		const { text, words } = readWords({ at: 1, text: '<00:01.00>but<00:01.50>ter<00:02.00>fly' });
		expect(text).toBe('butterfly');
		expect(words?.map(({ at, until }) => [at, until])).toEqual([[1, 1.5], [1.5, 2], [2, 2]]);
	});

	it('starts words before the first stamp with the line, and keeps a space between stamps', () => {
		const { text, words } = readWords({ at: 1, text: 'Oh <00:02.00>my<00:03.00> <00:04.00>love' });
		expect(text).toBe('Oh my love');
		expect(words?.map((word) => word.at)).toEqual([1, 2, 4]);
	});

	it('is a blank line when there is nothing between the stamps', () => {
		expect(readWords({ at: 5, text: '<00:05.00> <00:06.00>' })).toEqual({ at: 5, text: '' });
	});

	it('only strips the stamps of a line with no time of its own', () => {
		expect(readWords({ at: null, text: '<00:05.00>words<00:06.00>' })).toEqual({ at: null, text: 'words' });
	});
});

describe('sungShare', () => {
	const word = { at: 10, until: 12, text: 'held' };

	it('fills from the start of the word to the end of it', () => {
		expect([9.99, 10, 11, 12, 99].map((at) => sungShare(word, at))).toEqual([0, 0, 0.5, 1, 1]);
	});

	it('is sung all at once when the end is not known', () => {
		expect([9.99, 10].map((at) => sungShare({ ...word, until: 10 }, at))).toEqual([0, 1]);
	});
});
