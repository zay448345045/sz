using System.Collections.Generic;

namespace Manager
{
	public class NoteData : TimingBase
	{
		public class NoteInfo
		{
			public NotesTypeID note = (NotesTypeID)NotesTypeID.Def.End;

			public bool isNote
			{
				get
				{
					return note.getEnum() != NotesTypeID.Def.End;
				}
			}
		}

		public enum DetailSetType
		{
			none = 0,
			oldSet = 1,
			newSet = 2
		}

		public enum BeatType
		{
			BeatType04 = 0,
			BeatType08 = 1,
			BeatType16 = 2,
			BeatType24 = 3,
			BeatTypeOther = 4
		}

		public class Detail
		{
			public DetailSetType setType;
		}

		public float speed = 1f;

		public Detail detail = new Detail();

		public NoteInfo noteinfo = new NoteInfo();

		public NotesTypeID type;

		public BeatType beatType;

		public NoteData parent;

		public List<NoteData> child = new List<NoteData>();

		public bool isEach;

		public List<NoteData> eachChild = new List<NoteData>();

		public int option;

		public NotesTime end;

		public SlideData slideData = new SlideData();

		public int indexNote;

		public int indexSlide;

		public int indexEach;

		public int indexTouchGroup;

		public int startButtonPos;

		public TouchSensorType touchArea;

		public TouchEffectType effect;

		public NoteSize touchSize;

		public bool isUsed;

		public bool playAnsSoundHead;

		public bool playAnsSoundTail;

		public bool isJudged;

		public NoteData()
		{
			clear();
		}

		public void clear()
		{
			speed = 1f;
			type = new NotesTypeID();
			time.clear();
			end.clear();
			slideData.init();
			indexNote = -1;
			indexSlide = -1;
			indexEach = -1;
			indexTouchGroup = -1;
			isEach = false;
			isUsed = false;
			isJudged = false;
			playAnsSoundHead = false;
			playAnsSoundTail = false;
			touchArea = TouchSensorType.Invalid;
			parent = null;
			child.Clear();
			eachChild.Clear();
			startButtonPos = 0;
		}

		public NotesTime getEndTiming()
		{
			return end;
		}

		public float getLengthMsec()
		{
			return getEndTiming().msec - time.msec;
		}

		public float getLengthFrame()
		{
			return getLengthMsec() * 0.06f;
		}
	}
}
